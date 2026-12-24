using System;

namespace KingdomZombies.Core.Geometry;

/// <summary>A place on the flat map, or a direction and distance on it, in metres.</summary>
public readonly record struct MapPoint(float X, float Z)
{
    public float Length => MathF.Sqrt((X * X) + (Z * Z));

    /// <summary>The compass angle of this direction in radians: zero looks along +Z, and it grows toward +X.</summary>
    public float Angle => MathF.Atan2(X, Z);

    public static MapPoint operator +(MapPoint left, MapPoint right)
    {
        return new MapPoint(left.X + right.X, left.Z + right.Z);
    }

    public static MapPoint operator -(MapPoint left, MapPoint right)
    {
        return new MapPoint(left.X - right.X, left.Z - right.Z);
    }

    public static MapPoint operator *(MapPoint point, float scale)
    {
        return new MapPoint(point.X * scale, point.Z * scale);
    }

    /// <summary>Returns the unit direction of a compass angle.</summary>
    public static MapPoint FromAngle(float radians)
    {
        return new MapPoint(MathF.Sin(radians), MathF.Cos(radians));
    }

    public float DistanceTo(MapPoint other)
    {
        return (this - other).Length;
    }

    /// <summary>Returns this direction with length one, or zero for a zero direction.</summary>
    public MapPoint Normalized()
    {
        float length = Length;
        return length < 0.0001f ? default : new MapPoint(X / length, Z / length);
    }

    /// <summary>Returns the point reached by walking toward the target, without passing it.</summary>
    public MapPoint MovedToward(MapPoint target, float step)
    {
        MapPoint offset = target - this;
        float distance = offset.Length;
        return distance <= step || distance < 0.0001f ? target : this + (offset * (step / distance));
    }
}
