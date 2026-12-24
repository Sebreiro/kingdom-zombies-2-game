using Godot;
using KingdomZombies.Application.Messages;

namespace KingdomZombies.Game.CampSite;

/// <summary>The nodes of one building and what was last shown of it.</summary>
internal sealed class BuildingNode
{
    public BuildingNode(BuildingData data, string look, Node3D holder)
    {
        Data = data;
        Look = look;
        Holder = holder;
    }

    public BuildingData Data { get; set; }

    /// <summary>A short text that changes when the building has to be drawn anew.</summary>
    public string Look { get; }

    public Node3D Holder { get; }

    /// <summary>The leaf of a gate, or null.</summary>
    public Node3D? Door { get; set; }

    /// <summary>The fire of a camp center, or null.</summary>
    public OmniLight3D? Fire { get; set; }

    /// <summary>The floodlight of a camp center of the top level, lit at night, or null.</summary>
    public OmniLight3D? Flood { get; set; }

    /// <summary>How high above the ground a guard stands, or zero.</summary>
    public float GuardHeight { get; set; }
}
