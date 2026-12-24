namespace KingdomZombies.Application.Messages;

/// <summary>One log as it is sent. A carried log has the number of the survivor who carries it.</summary>
public sealed record LogData(int Id, float X, float Z, float Angle, int CarrierId);
