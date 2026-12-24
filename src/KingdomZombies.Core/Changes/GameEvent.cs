using KingdomZombies.Core.Geometry;

namespace KingdomZombies.Core.Changes;

/// <summary>
/// One thing that happened: what, where, to whom, and a number that depends on the kind, such as the day that
/// started or the size of a wave. A shot also says where it was aimed, and its number is the speed of a tracer
/// round, or zero for a round that leaves no light.
/// </summary>
public readonly record struct GameEvent(
    GameEventKind Kind,
    MapPoint Position,
    int Subject = 0,
    int Value = 0,
    MapPoint Aim = default);
