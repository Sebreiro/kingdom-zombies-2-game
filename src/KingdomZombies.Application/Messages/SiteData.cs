namespace KingdomZombies.Application.Messages;

/// <summary>One ruin as it is sent: its model, the cells it covers and how it is turned.</summary>
public sealed record SiteData(int Id, string Kind, int X, int Z, int Width, int Depth, int QuarterTurns);
