using System;
using System.Collections.Generic;
using KingdomZombies.Core.Geometry;

namespace KingdomZombies.Core.Survivors;

/// <summary>What a survivor without a player is in the middle of: the step of their work, their path, their fight.</summary>
internal sealed class Errand
{
    /// <summary>The step of the current routine. Each routine numbers its own.</summary>
    public int Step { get; set; }

    /// <summary>The tree, log, building or ruin the routine is about.</summary>
    public int TargetId { get; set; }

    public float Timer { get; set; }

    public MapPoint Spot { get; set; }

    /// <summary>What is carried to the stash, by item id.</summary>
    public Dictionary<string, int> Haul { get; } = new(StringComparer.Ordinal);

    /// <summary>What was taken from the stash for a recipe and is not used up yet, by item id.</summary>
    public Dictionary<string, int> Paid { get; } = new(StringComparer.Ordinal);

    public IReadOnlyList<GridCell> Path { get; set; } = [];

    public int PathIndex { get; set; }

    public GridCell PathGoal { get; set; }

    public int PathVersion { get; set; } = -1;

    public int FoeId { get; set; }

    public float ThinkCooldown { get; set; }

    public float FireCooldown { get; set; }

    public float CareCooldown { get; set; }

    public bool WasCalledToArms { get; set; }

    public bool HasArmed { get; set; }

    /// <summary>The slot of the firearm the survivor can shoot with, or null when they have none with rounds.</summary>
    public Inventory.EquipmentSlot? GunSlot { get; set; }

    public void Restart()
    {
        Step = 0;
        TargetId = 0;
        Timer = 0f;
        Haul.Clear();
    }
}
