using KingdomZombies.Core.Geometry;

namespace KingdomZombies.Core.Terrain;

/// <summary>
/// The ground of the world as a square of cells. Each cell is free or holds one thing: a tree, a rock, part of a
/// ruin or part of a building. Paths are found over these cells.
/// </summary>
public sealed class WorldMap
{
    /// <summary>The number of cells along each side.</summary>
    public const int Size = 200;

    /// <summary>The length of each side in metres.</summary>
    public const float Metres = Size * GridCell.Size;

    private readonly CellUse[] _use = new CellUse[Size * Size];
    private readonly int[] _owner = new int[Size * Size];

    /// <summary>The middle of the map, where the camp starts.</summary>
    public static MapPoint Center => new(Metres / 2f, Metres / 2f);

    /// <summary>Grows by one whenever a cell changes, so a path worked out earlier can be thrown away.</summary>
    public int Version { get; private set; }

    public static bool Contains(GridCell cell)
    {
        return cell.X >= 0 && cell.Z >= 0 && cell.X < Size && cell.Z < Size;
    }

    public static int IndexOf(GridCell cell)
    {
        return (cell.Z * Size) + cell.X;
    }

    public static GridCell CellAt(int index)
    {
        return new GridCell(index % Size, index / Size);
    }

    /// <summary>Returns what stands on the cell. Outside the map everything counts as rock.</summary>
    public CellUse UseAt(GridCell cell)
    {
        return Contains(cell) ? _use[IndexOf(cell)] : CellUse.Rock;
    }

    /// <summary>Returns the number of the building or tree on the cell, or zero.</summary>
    public int OwnerAt(GridCell cell)
    {
        return Contains(cell) ? _owner[IndexOf(cell)] : 0;
    }

    public void Set(GridCell cell, CellUse use, int owner = 0)
    {
        if (!Contains(cell))
        {
            return;
        }

        _use[IndexOf(cell)] = use;
        _owner[IndexOf(cell)] = owner;
        Version++;
    }

    public void Clear(GridCell cell)
    {
        Set(cell, CellUse.Free);
    }

    /// <summary>Tells whether the walker can step on the cell without breaking anything.</summary>
    public bool IsOpenTo(GridCell cell, Walker walker)
    {
        return UseAt(cell) switch
        {
            CellUse.Free or CellUse.Trap or CellUse.Stump or CellUse.Tree => true,
            CellUse.Gate => walker == Walker.Survivor,
            _ => false,
        };
    }

    /// <summary>Tells whether a zombie can tear down what stands on the cell.</summary>
    public bool IsBreakable(GridCell cell)
    {
        return UseAt(cell) is CellUse.Building or CellUse.Wall or CellUse.Gate;
    }
}
