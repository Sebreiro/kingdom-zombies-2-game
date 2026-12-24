using System;
using KingdomZombies.Core.Geometry;

namespace KingdomZombies.Core.Forest;

/// <summary>One of the big logs a felled tree becomes. It lies on the ground or is carried by a survivor.</summary>
public sealed class Log
{
    /// <summary>How long a log is, in metres.</summary>
    public const float Length = 2f;

    public Log(int id, MapPoint position, float angle)
    {
        Id = id;
        Position = position;
        Angle = angle;
    }

    public int Id { get; }

    public MapPoint Position { get; set; }

    /// <summary>The direction the log lies along.</summary>
    public float Angle { get; set; }

    /// <summary>The survivor who carries it, or zero while it lies.</summary>
    public int CarrierId { get; set; }

    /// <summary>Returns how far a point is from the nearest place along the log, in metres.</summary>
    public float DistanceTo(MapPoint point)
    {
        var axis = MapPoint.FromAngle(Angle);
        MapPoint offset = point - Position;
        float along = Math.Clamp((offset.X * axis.X) + (offset.Z * axis.Z), -Length / 2f, Length / 2f);
        return (Position + (axis * along)).DistanceTo(point);
    }
}
