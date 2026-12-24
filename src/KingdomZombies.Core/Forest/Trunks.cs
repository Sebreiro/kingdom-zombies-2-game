using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Terrain;

namespace KingdomZombies.Core.Forest;

/// <summary>Keeps walkers out of tree trunks. A tree does not close its cell: whoever walks there goes around the trunk.</summary>
public static class Trunks
{
    private const float Clearance = 0.7f;

    /// <summary>Returns the point, moved out of the trunk of the tree in its cell when it is too close to it.</summary>
    public static MapPoint Around(WorldMap map, Woodland woods, MapPoint point)
    {
        var cell = GridCell.At(point);
        if (map.UseAt(cell) != CellUse.Tree || woods.FindTree(map.OwnerAt(cell)) is not WoodTree tree)
        {
            return point;
        }

        MapPoint away = point - tree.Position;
        float distance = away.Length;
        if (distance >= Clearance)
        {
            return point;
        }

        MapPoint direction = distance < 0.01f ? new MapPoint(1f, 0f) : away.Normalized();
        return tree.Position + (direction * Clearance);
    }
}
