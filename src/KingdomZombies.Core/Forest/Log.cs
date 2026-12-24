using KingdomZombies.Core.Geometry;

namespace KingdomZombies.Core.Forest;

/// <summary>One of the big logs a felled tree becomes. It lies on the ground or is carried by a survivor.</summary>
public sealed class Log
{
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
}
