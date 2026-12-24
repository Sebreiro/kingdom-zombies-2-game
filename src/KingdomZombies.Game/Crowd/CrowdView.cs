using System.Collections.Generic;
using System.Linq;
using Godot;
using KingdomZombies.Application.Codec;
using KingdomZombies.Application.Messages;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Core.Horde;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Survivors;
using KingdomZombies.Game.CampSite;
using KingdomZombies.Game.Guns;
using KingdomZombies.Game.Scenery;

namespace KingdomZombies.Game.Crowd;

/// <summary>Draws every survivor but the player's own, and every zombie, from what the host reports many times a second.</summary>
public sealed partial class CrowdView : Node3D
{
    private const float WalkPace = 1.25f;
    private const float RunPace = 2.86f;
    private const float CarryPace = 0.93f;
    private const float ZombieWalkPace = 0.73f;
    private const float ZombieRunPace = 2.36f;
    private static readonly Vector3 _inFist = new(0f, -0.05f, 0.015f);
    private static readonly Color[] _shirts = [new(0.36f, 0.42f, 0.3f), new(0.5f, 0.3f, 0.25f), new(0.25f, 0.33f, 0.45f), new(0.55f, 0.5f, 0.38f), new(0.3f, 0.3f, 0.32f), new(0.45f, 0.38f, 0.5f)];
    private static readonly Color[] _hairs = [new(0.12f, 0.09f, 0.07f), new(0.45f, 0.3f, 0.15f), new(0.75f, 0.65f, 0.4f), new(0.3f, 0.3f, 0.3f)];

    private readonly Dictionary<int, CharacterView> _survivors = [];
    private readonly Dictionary<int, CharacterView> _zombies = [];

    // Set in Setup.
    private ClientWorld _client = null!;
    private CampView _camp = null!;

    public void Setup(ClientWorld client, CampView camp)
    {
        _client = client;
        _camp = camp;
    }

    /// <summary>Where a survivor on the screen stands, feet on the ground and facing +Z, or null.</summary>
    public Transform3D? PlaceOf(int survivorId)
    {
        return _survivors.TryGetValue(survivorId, out CharacterView? view) ? view.Transform : null;
    }

    public void Show(SnapshotMessage snapshot)
    {
        foreach (SurvivorState state in snapshot.Survivors)
        {
            if (state.Id != _client.Self.SurvivorId)
            {
                Show(state);
            }
        }

        foreach (ZombieState state in snapshot.Zombies)
        {
            Show(state);
        }

        if (_survivors.Remove(_client.Self.SurvivorId, out CharacterView? own))
        {
            own.QueueFree();
        }

        Bury(_survivors, [.. snapshot.Survivors.Where(state => state.Id != _client.Self.SurvivorId).Select(state => state.Id)]);
        Bury(_zombies, [.. snapshot.Zombies.Select(state => state.Id)]);
    }

    /// <summary>Dresses a survivor in what the host says they wear and hold.</summary>
    public void Dress(SurvivorData look)
    {
        if (!_survivors.TryGetValue(look.Id, out CharacterView? view))
        {
            return;
        }

        view.Tint("shirt", _shirts[look.Look % _shirts.Length]);
        view.Tint("hair", _hairs[look.Look / _shirts.Length % _hairs.Length]);
        Node3D? held = look.Held is null ? null : WeaponModel.Build(ItemCodec.ToItem(look.Held, _client.Catalog));
        view.Attach("held", "hand.R", held, _inFist);
        foreach (EquipmentSlot slot in new[] { EquipmentSlot.Headwear, EquipmentSlot.BodyArmor, EquipmentSlot.Rig, EquipmentSlot.Backpack })
        {
            Node3D? worn = look.Worn.TryGetValue(slot, out string? templateId) && WornModel(_client.Catalog[templateId]) is string model
                ? ModelLibrary.Create(model)
                : null;
            view.Attach(slot.ToString(), slot == EquipmentSlot.Headwear ? "head" : "chest", worn, Vector3.Zero);
        }
    }

    private static string? WornModel(ItemTemplate template)
    {
        return template.Model.StartsWith("gear/", System.StringComparison.Ordinal) ? template.Model : null;
    }

    private static void Bury(Dictionary<int, CharacterView> views, HashSet<int> alive)
    {
        foreach (int id in views.Keys.Where(id => !alive.Contains(id)).ToList())
        {
            views[id].Die();
            views.Remove(id);
        }
    }

    private void Show(SurvivorState state)
    {
        if (!_survivors.TryGetValue(state.Id, out CharacterView? view))
        {
            view = new CharacterView();
            AddChild(view);
            view.Setup("characters/survivor", 1f);
            Colliders.AddCapsule(view, TargetKind.Survivor, state.Id, Layers.Usable, 0.35f, 1.8f);
            _survivors[state.Id] = view;
            if (_client.Survivors.TryGetValue(state.Id, out SurvivorData? look))
            {
                Dress(look);
            }
        }

        Vector3 place = MapSpace.ToScene(state.X, state.Z);
        place.Y = state.IsElevated ? _camp.GuardHeightAt(place) : 0f;
        view.MoveTo(place, state.Facing);
        view.SetPosture(state.Act switch { SurvivorAct.Crouch => 1, SurvivorAct.Prone => 2, _ => 0 });
        (string animation, float pace) = state.Act switch
        {
            SurvivorAct.Carry => ("carry", Mathf.Max(0.2f, view.Speed / CarryPace)),
            SurvivorAct.Work or SurvivorAct.Chop => ("work", 1f),
            SurvivorAct.Aim => ("aim", 1f),
            SurvivorAct.Melee => ("melee", 1f),
            _ when view.Speed > 2.2f => ("run", view.Speed / RunPace),
            _ when view.Speed > 0.3f => ("walk", view.Speed / WalkPace),
            _ => ("idle", 1f),
        };
        view.Animate(animation, Mathf.Clamp(pace, 0.4f, 2.6f));
    }

    private void Show(ZombieState state)
    {
        if (!_zombies.TryGetValue(state.Id, out CharacterView? view))
        {
            var spec = ZombieSpec.Of(state.Kind);
            view = new CharacterView();
            AddChild(view);
            view.Setup("characters/zombie", spec.Scale);
            Colliders.AddCapsule(view, TargetKind.Zombie, state.Id, Layers.Zombies, 0.38f * spec.Scale, 1.8f * spec.Scale);
            if (state.Kind == ZombieKind.Armored)
            {
                view.Attach("vest", "chest", ModelLibrary.Create("gear/plate_vest"), Vector3.Zero);
                view.Attach("helmet", "head", ModelLibrary.Create("gear/helmet"), Vector3.Zero);
            }

            _zombies[state.Id] = view;
        }

        view.MoveTo(MapSpace.ToScene(state.X, state.Z), state.Facing);
        (string animation, float pace) = state.Act switch
        {
            ZombieAct.Attack => ("attack", 1f),
            ZombieAct.Walk when view.Speed > 2.6f => ("run", view.Speed / ZombieRunPace),
            ZombieAct.Walk => ("walk", view.Speed / ZombieWalkPace),
            _ => ("idle", 1f),
        };
        view.Animate(animation, Mathf.Clamp(pace, 0.5f, 2.6f));
    }
}
