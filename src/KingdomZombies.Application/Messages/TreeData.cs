using System.Collections.Generic;
using KingdomZombies.Core.Forest;

namespace KingdomZombies.Application.Messages;

/// <summary>One tree as it is sent.</summary>
public sealed record TreeData
{
    public int Id { get; init; }

    public float X { get; init; }

    public float Z { get; init; }

    public int Variant { get; init; }

    public float Scale { get; init; }

    public TreeStage Stage { get; init; }

    public float FallAngle { get; init; }

    public IReadOnlyList<CutData> Cuts { get; init; } = [];
}
