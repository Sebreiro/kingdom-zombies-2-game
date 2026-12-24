using System.Collections.Generic;
using KingdomZombies.Core.Geometry;

namespace KingdomZombies.Core.Forest;

/// <summary>One tree: where it stands, how much wood is left to cut through, and the cuts on its trunk.</summary>
public sealed class WoodTree
{
    /// <summary>The chopping a whole trunk takes.</summary>
    public const float FullWood = 100f;

    private const int KeptCuts = 16;

    private readonly List<AxeCut> _cuts = [];

    public WoodTree(int id, GridCell cell, MapPoint position, int variant, float scale)
    {
        Id = id;
        Cell = cell;
        Position = position;
        Variant = variant;
        Scale = scale;
    }

    public int Id { get; }

    public GridCell Cell { get; }

    public MapPoint Position { get; }

    /// <summary>Which tree model it is.</summary>
    public int Variant { get; }

    public float Scale { get; }

    public float Wood { get; private set; } = FullWood;

    public TreeStage Stage { get; private set; }

    /// <summary>The direction the tree falls or fell in.</summary>
    public float FallAngle { get; private set; }

    /// <summary>The seconds until a falling tree lies, or until a stump is a tree again.</summary>
    public float Countdown { get; set; }

    public IReadOnlyList<AxeCut> Cuts => _cuts;

    /// <summary>Records a blow. Returns true when it cut the trunk through.</summary>
    public bool Cut(AxeCut cut, float power)
    {
        _cuts.Add(cut);
        if (_cuts.Count > KeptCuts)
        {
            _cuts.RemoveAt(0);
        }

        Wood -= power;
        return Wood <= 0f;
    }

    public void Fall(float angle, float seconds)
    {
        Stage = TreeStage.Falling;
        FallAngle = angle;
        Countdown = seconds;
    }

    public void BecomeStump(float regrowSeconds)
    {
        Stage = TreeStage.Stump;
        Countdown = regrowSeconds;
        _cuts.Clear();
    }

    public void Regrow()
    {
        Stage = TreeStage.Standing;
        Wood = FullWood;
        Countdown = 0f;
    }
}
