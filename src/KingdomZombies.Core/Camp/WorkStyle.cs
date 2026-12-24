namespace KingdomZombies.Core.Camp;

/// <summary>How the survivors assigned to a building spend their day.</summary>
public enum WorkStyle
{
    /// <summary>The building has no workers.</summary>
    None,

    /// <summary>Fell trees nearby and carry the logs to the stash.</summary>
    Lumber,

    /// <summary>Work at the building, then carry what it yields to the stash.</summary>
    Field,

    /// <summary>Walk to a ruin, search it, and carry the finds to the stash.</summary>
    Scavenge,

    /// <summary>Fetch a recipe's inputs from the stash, work at the building, carry the result back.</summary>
    Craft,

    /// <summary>Stay at the building, which then has its effect on the camp.</summary>
    Tend,

    /// <summary>Stand on the building and shoot.</summary>
    Guard,
}
