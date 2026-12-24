using System;
using System.Collections.Generic;
using Godot;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Game.Scenery;
using KingdomZombies.Game.Sound;

namespace KingdomZombies.Game.Guns;

/// <summary>The empty cases that fly out of the weapons, bounce on the ground, lie there for a while and go.</summary>
public sealed partial class SpentCases : Node3D
{
    private const int Most = 60;
    private const float LieSeconds = 9f;
    private const float Gravity = 9.81f;
    private const float FloorReach = 12f;

    private static readonly StandardMaterial3D _brass = Metal(new Color(0.78f, 0.56f, 0.22f));
    private static readonly StandardMaterial3D _steel = Metal(new Color(0.34f, 0.32f, 0.25f));

    private readonly List<FlyingCase> _cases = [];

    // Set in Setup.
    private SoundBank _sounds = null!;

    public void Setup(SoundBank sounds)
    {
        _sounds = sounds;
    }

    /// <summary>Throws a case out of a port with a speed, in the size of its cartridge.</summary>
    public void Eject(Vector3 place, Vector3 velocity, string caliber)
    {
        if (_cases.Count >= Most)
        {
            _cases[0].Node.QueueFree();
            _cases.RemoveAt(0);
        }

        (float radius, float length, StandardMaterial3D metal) = caliber switch
        {
            Calibers.Pistol9x19 => (0.005f, 0.019f, _brass),
            Calibers.Rifle762x39 => (0.0056f, 0.0385f, _steel),
            Calibers.Rifle545x39 => (0.005f, 0.0395f, _steel),
            Calibers.Rifle762x51 => (0.006f, 0.051f, _brass),
            _ => (0.0048f, 0.0445f, _brass),
        };
        MeshInstance3D node = new()
        {
            Mesh = new CylinderMesh { TopRadius = radius * 0.8f, BottomRadius = radius, Height = length, RadialSegments = 6, Rings = 1 },
            MaterialOverride = metal,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
        AddChild(node);
        node.GlobalPosition = place;
        node.Rotation = new Vector3((float)GD.RandRange(0d, 6d), (float)GD.RandRange(0d, 6d), 0f);
        Vector3 spin = new((float)GD.RandRange(-25d, 25d), (float)GD.RandRange(-25d, 25d), (float)GD.RandRange(-12d, 12d));
        _cases.Add(new FlyingCase(node, FloorBelow(place) + radius) { Velocity = velocity, Spin = spin });
    }

    public override void _Process(double delta)
    {
        float seconds = Math.Min((float)delta, 0.05f);
        for (int index = _cases.Count - 1; index >= 0; index--)
        {
            FlyingCase spent = _cases[index];
            spent.Age += seconds;
            if (spent.Age > LieSeconds)
            {
                spent.Node.QueueFree();
                _cases.RemoveAt(index);
            }
            else if (!spent.IsResting)
            {
                Move(spent, seconds);
            }
        }
    }

    private static StandardMaterial3D Metal(Color color)
    {
        return new StandardMaterial3D { AlbedoColor = color, Metallic = 0.6f, Roughness = 0.4f };
    }

    private void Move(FlyingCase spent, float seconds)
    {
        spent.Velocity += new Vector3(0f, -Gravity * seconds, 0f);
        Vector3 place = spent.Node.GlobalPosition + (spent.Velocity * seconds);
        spent.Node.Rotation += spent.Spin * seconds;
        if (place.Y <= spent.Floor && spent.Velocity.Y < 0f)
        {
            place.Y = spent.Floor;
            if (!spent.HasLanded)
            {
                spent.HasLanded = true;
                _sounds.PlayAt("case", place, -20f, (float)GD.RandRange(0.9d, 1.15d));
            }

            // Lying on its side at the end, whichever way it came down.
            spent.IsResting = spent.Velocity.Y > -0.9f;
            spent.Velocity = new Vector3(spent.Velocity.X * 0.5f, -spent.Velocity.Y * 0.32f, spent.Velocity.Z * 0.5f);
            spent.Spin *= 0.6f;
            if (spent.IsResting)
            {
                spent.Node.Rotation = new Vector3(Mathf.Pi / 2f, spent.Node.Rotation.Y, 0f);
            }
        }

        spent.Node.GlobalPosition = place;
    }

    // The height of what is below the port: the ground, or the floor of a tower.
    private float FloorBelow(Vector3 place)
    {
        Godot.Collections.Dictionary hit = GetWorld3D().DirectSpaceState.IntersectRay(
            PhysicsRayQueryParameters3D.Create(place, place + (Vector3.Down * FloorReach), Layers.Solid));
        return hit.Count > 0 ? hit["position"].AsVector3().Y : 0f;
    }
}
