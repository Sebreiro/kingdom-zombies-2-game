using Godot;
using KingdomZombies.Core.Geometry;

namespace KingdomZombies.Game.Scenery;

/// <summary>Turns places on the flat map into places in the 3D scene and back. A map angle is a turn about the Y axis.</summary>
internal static class MapSpace
{
    public static Vector3 ToScene(float x, float z, float height = 0f)
    {
        return new Vector3(x, height, z);
    }

    public static Vector3 ToScene(MapPoint point, float height = 0f)
    {
        return new Vector3(point.X, height, point.Z);
    }

    public static MapPoint ToMap(Vector3 place)
    {
        return new MapPoint(place.X, place.Z);
    }

    /// <summary>The middle of a block of grid cells, on the ground.</summary>
    public static Vector3 CenterOf(int cellX, int cellZ, int width, int depth)
    {
        return new Vector3((cellX + (width / 2f)) * GridCell.Size, 0f, (cellZ + (depth / 2f)) * GridCell.Size);
    }
}
