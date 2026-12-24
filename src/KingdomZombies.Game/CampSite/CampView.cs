using System.Collections.Generic;
using System.Linq;
using Godot;
using KingdomZombies.Application.Messages;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Game.Scenery;

namespace KingdomZombies.Game.CampSite;

/// <summary>Draws the buildings of the camp: a scaffold while one is built, then the model of its level.</summary>
public sealed partial class CampView : Node3D
{
    private const float DoorReach = 3.5f;
    private static readonly (int X, int Z)[] _sides = [(0, 1), (1, 0), (0, -1), (-1, 0)];

    private readonly Dictionary<int, BuildingNode> _nodes = [];
    private bool _areWallsStale;
    private float _flicker;

    // Set in Setup.
    private ClientWorld _client = null!;

    public void Setup(ClientWorld client)
    {
        _client = client;
    }

    public void Show(BuildingData building)
    {
        string look = $"{building.Kind}|{building.Level}|{building.IsBuilt}|{building.WorkLeft > 0f}";
        if (_nodes.TryGetValue(building.Id, out BuildingNode? known) && known.Look == look)
        {
            known.Data = building;
            return;
        }

        Remove(building.Id);
        BuildingDefinition definition = BuildingCatalog.Of(building.Kind);
        Building plan = new(0, definition, new GridCell(building.X, building.Z), building.QuarterTurns);
        bool isWall = building.Kind == BuildingKind.Wall;
        Node3D holder = new()
        {
            Position = MapSpace.ToScene(plan.Center),
            Rotation = new Vector3(0f, isWall ? 0f : building.QuarterTurns * Mathf.Pi / 2f, 0f),
        };
        AddChild(holder);
        BuildingNode node = new(building, look, holder);
        _nodes[building.Id] = node;
        if (building.IsBuilt)
        {
            AddModel(node, definition);
        }

        if (!building.IsBuilt || building.WorkLeft > 0f)
        {
            AddScaffold(node, definition);
        }

        _areWallsStale |= building.Kind is BuildingKind.Wall or BuildingKind.Gate;
    }

    public void Remove(int id)
    {
        if (_nodes.Remove(id, out BuildingNode? node))
        {
            _areWallsStale |= node.Data.Kind is BuildingKind.Wall or BuildingKind.Gate;
            node.Holder.QueueFree();
        }
    }

    /// <summary>How high above the ground a guard at a place stands: the platform of the tower there, or zero.</summary>
    public float GuardHeightAt(Vector3 place)
    {
        return _nodes.Values
            .Where(node => node.GuardHeight > 0f && node.Holder.Position.DistanceTo(new Vector3(place.X, 0f, place.Z)) < 1.6f)
            .Select(node => node.GuardHeight)
            .FirstOrDefault();
    }

    public override void _Process(double delta)
    {
        if (_areWallsStale)
        {
            _areWallsStale = false;
            JoinWalls();
        }

        _flicker += (float)delta;
        foreach (BuildingNode node in _nodes.Values)
        {
            if (node.Fire is not null)
            {
                node.Fire.LightEnergy = (_client.IsNight ? 4.5f : 2f) + (Mathf.Sin(_flicker * 9f) * 0.25f) + (Mathf.Sin(_flicker * 23f) * 0.15f);
            }

            if (node.Flood is not null)
            {
                node.Flood.Visible = _client.IsNight;
            }

            if (node.Door is not null)
            {
                bool isOpen = _client.Now.Survivors.Any(survivor => MapSpace.ToScene(survivor.X, survivor.Z).DistanceTo(node.Holder.Position) < DoorReach);
                float turn = Mathf.MoveToward(node.Door.Rotation.Y, isOpen ? Mathf.DegToRad(105f) : 0f, (float)delta * 3f);
                node.Door.Rotation = new Vector3(0f, turn, 0f);
            }
        }
    }

    private static void AddModel(BuildingNode node, BuildingDefinition definition)
    {
        BuildingData building = node.Data;
        string name = building.Kind == BuildingKind.Wall ? $"buildings/wall_{building.Level}_post" : $"buildings/{definition.Model}_{building.Level}";
        Node3D model = ModelLibrary.Create(name);
        node.Holder.AddChild(model);
        node.Door = ModelLibrary.Find(model, "door");
        node.GuardHeight = ModelLibrary.Find(model, "guard_point")?.Position.Y ?? 0f;
        if (building.Kind == BuildingKind.SpikeTrap)
        {
            // A trap is walked and shot over, but it can be used, and hammered when it is worn.
            Colliders.AddBox(model, TargetKind.Building, building.Id, Layers.Usable | Layers.Low, new Aabb(-0.9f, 0f, -0.9f, 1.8f, 0.5f, 1.8f));
        }
        else
        {
            Colliders.AddExact(model, TargetKind.Building, building.Id, mesh => mesh != node.Door && mesh.Name != "flame");
        }

        if (ModelLibrary.Find(model, "flame") is Node3D flame)
        {
            node.Fire = new OmniLight3D { LightColor = new Color(1f, 0.55f, 0.2f), OmniRange = 26f, OmniAttenuation = 0.7f, Position = new Vector3(0f, 1.6f, 0f) };
            flame.AddChild(node.Fire);
        }

        if (building.Kind == BuildingKind.CampCenter && building.Level >= BuildingDefinition.MaximumLevel)
        {
            node.Flood = new OmniLight3D { LightColor = new Color(0.85f, 0.92f, 1f), LightEnergy = 3f, OmniRange = 46f, OmniAttenuation = 0.6f, Position = new Vector3(0f, 7.5f, 0f) };
            model.AddChild(node.Flood);
        }
    }

    private static void AddScaffold(BuildingNode node, BuildingDefinition definition)
    {
        Node3D scaffold = ModelLibrary.Create("buildings/construction_site");
        scaffold.Scale = new Vector3(definition.Width, 1f, definition.Depth);
        node.Holder.AddChild(scaffold);
        if (!node.Data.IsBuilt)
        {
            Aabb bounds = new(-definition.Width * 0.8f, 0f, -definition.Depth * 0.8f, definition.Width * 1.6f, 2f, definition.Depth * 1.6f);
            Colliders.AddBox(node.Holder, TargetKind.Building, node.Data.Id, Layers.Solid, bounds);
        }
    }

    // Gives every finished wall an arm toward each wall or gate beside it.
    private void JoinWalls()
    {
        var barrier = _nodes.Values
            .Where(node => node.Data.Kind is BuildingKind.Wall or BuildingKind.Gate)
            .ToDictionary(node => (node.Data.X, node.Data.Z));
        foreach (BuildingNode wall in barrier.Values.Where(node => node.Data is { Kind: BuildingKind.Wall, IsBuilt: true }))
        {
            foreach (Node old in wall.Holder.GetChildren().Where(child => child.IsInGroup("arm")))
            {
                old.QueueFree();
            }

            foreach ((int x, int z) in _sides)
            {
                if (barrier.ContainsKey((wall.Data.X + x, wall.Data.Z + z)))
                {
                    Node3D arm = ModelLibrary.Create($"buildings/wall_{wall.Data.Level}_arm");
                    arm.Rotation = new Vector3(0f, Mathf.Atan2(x, z), 0f);
                    arm.AddToGroup("arm");
                    wall.Holder.AddChild(arm);
                    Colliders.AddExact(arm, TargetKind.Building, wall.Data.Id);
                }
            }
        }
    }
}
