namespace KingdomZombies.Core.Terrain;

/// <summary>What stands on a cell of the map. It decides who can walk there and what a zombie does about it.</summary>
public enum CellUse
{
    Free,
    Rock,
    Tree,
    Ruin,
    Building,
    Wall,
    Gate,
    Trap,

    /// <summary>What is left of a felled tree. It can be walked over.</summary>
    Stump,
}
