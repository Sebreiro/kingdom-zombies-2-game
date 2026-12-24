namespace KingdomZombies.Game.Guns;

/// <summary>Where the left hand is on a weapon.</summary>
public enum HandPlace
{
    /// <summary>Under the handguard, on a foregrip, or round the other hand on a pistol.</summary>
    Support,

    /// <summary>On the magazine, wherever the magazine is.</summary>
    Magazine,

    /// <summary>On what is pulled to work the bolt: the bolt handle, the charging handle or the slide.</summary>
    Handle,

    /// <summary>On the lever at the left side that lets a bolt held open go forward.</summary>
    Catch,
}
