using KingdomZombies.Core.Geometry;

namespace KingdomZombies.Core.Loot;

/// <summary>One ruin of the map: a wrecked house, a crashed helicopter, a car left on the road.</summary>
public sealed class RuinSite
{
    public RuinSite(int id, string kind, GridCell origin, int width, int depth, int quarterTurns, int searchesLeft)
    {
        Id = id;
        Kind = kind;
        Origin = origin;
        Width = width;
        Depth = depth;
        QuarterTurns = quarterTurns;
        SearchesLeft = searchesLeft;
    }

    public int Id { get; }

    /// <summary>The name of the ruin model.</summary>
    public string Kind { get; }

    /// <summary>The cell with the smallest coordinates that the ruin covers.</summary>
    public GridCell Origin { get; }

    /// <summary>The cells it covers along X and along Z, as it is turned.</summary>
    public int Width { get; }

    public int Depth { get; }

    /// <summary>How many quarter turns the ruin is turned: zero faces +Z, one faces +X.</summary>
    public int QuarterTurns { get; }

    /// <summary>How many more times a scavenger finds a full load here.</summary>
    public int SearchesLeft { get; set; }

    public MapPoint Center => new(
        (Origin.X + (Width / 2f)) * GridCell.Size,
        (Origin.Z + (Depth / 2f)) * GridCell.Size);

    /// <summary>A point just outside the middle of the front, where a scavenger stands.</summary>
    public MapPoint Entry => Center + (Forward * (((QuarterTurns % 2 == 0 ? Depth : Width) * GridCell.Size / 2f) + 1.5f));

    /// <summary>The direction the front of the ruin faces.</summary>
    public MapPoint Forward => QuarterTurns switch
    {
        0 => new MapPoint(0f, 1f),
        1 => new MapPoint(1f, 0f),
        2 => new MapPoint(0f, -1f),
        _ => new MapPoint(-1f, 0f),
    };

    /// <summary>Turns a point given from the middle of the unturned ruin into a point on the map.</summary>
    public MapPoint ToMap(float x, float z)
    {
        return Center + QuarterTurns switch
        {
            0 => new MapPoint(x, z),
            1 => new MapPoint(z, -x),
            2 => new MapPoint(-x, -z),
            _ => new MapPoint(-z, x),
        };
    }
}
