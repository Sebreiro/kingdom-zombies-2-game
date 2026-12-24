using Godot;
using KingdomZombies.Application.Messages;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Core.Terrain;

namespace KingdomZombies.Game.Scenery;

/// <summary>The ground and what never changes on it: the rocks and the ruins.</summary>
public sealed partial class Terrain : Node3D
{
    private const float Margin = 300f;
    private const float CampRadius = 22f;
    private static readonly string[] _rocks = ["nature/rock_a", "nature/rock_b"];

    /// <summary>Builds the ground, the rocks and the ruins of the world the player was sent.</summary>
    public void Setup(ClientWorld client)
    {
        AddGround();
        foreach (RockData rock in client.Rocks)
        {
            Node3D model = ModelLibrary.Create(_rocks[rock.Variant % _rocks.Length]);
            model.Position = MapSpace.ToScene(rock.X, rock.Z);
            model.Rotation = new Vector3(0f, rock.Angle, 0f);
            model.Scale = Vector3.One * rock.Scale;
            AddChild(model);
            Colliders.AddExact(model, TargetKind.Scenery, 0);
        }

        foreach (SiteData site in client.Sites)
        {
            Node3D model = ModelLibrary.Create($"ruins/{site.Kind}");
            model.Position = MapSpace.CenterOf(site.X, site.Z, site.Width, site.Depth);
            model.Rotation = new Vector3(0f, site.QuarterTurns * Mathf.Pi / 2f, 0f);
            AddChild(model);
            Colliders.AddExact(model, TargetKind.Scenery, site.Id);
        }
    }

    private void AddGround()
    {
        float size = WorldMap.Metres + (Margin * 2f);
        NoiseTexture2D patches = new()
        {
            Width = 512,
            Height = 512,
            Seamless = true,
            Noise = new FastNoiseLite { Frequency = 0.012f, FractalOctaves = 4 },
            ColorRamp = new Gradient { Colors = [new Color(0.2f, 0.27f, 0.13f), new Color(0.3f, 0.36f, 0.17f), new Color(0.36f, 0.34f, 0.2f)], Offsets = [0f, 0.6f, 1f] },
        };
        StandardMaterial3D grass = new() { AlbedoTexture = patches, Uv1Scale = new Vector3(14f, 14f, 1f), Roughness = 1f };
        Vector3 middle = MapSpace.ToScene(WorldMap.Metres / 2f, WorldMap.Metres / 2f);
        AddChild(new MeshInstance3D { Mesh = new PlaneMesh { Size = new Vector2(size, size) }, MaterialOverride = grass, Position = middle });
        StandardMaterial3D dirt = new() { AlbedoColor = new Color(0.33f, 0.27f, 0.19f), Roughness = 1f };
        AddChild(new MeshInstance3D
        {
            Mesh = new CylinderMesh { TopRadius = CampRadius, BottomRadius = CampRadius + 2f, Height = 0.04f, RadialSegments = 40 },
            MaterialOverride = dirt,
            Position = middle + new Vector3(0f, 0.005f, 0f),
        });
        TargetBody ground = new() { Kind = TargetKind.Ground, CollisionLayer = Layers.Solid, CollisionMask = 0 };
        ground.AddChild(new CollisionShape3D { Shape = new WorldBoundaryShape3D() });
        AddChild(ground);
    }
}
