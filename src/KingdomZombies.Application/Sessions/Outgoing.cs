using KingdomZombies.Application.Messages;

namespace KingdomZombies.Application.Sessions;

/// <summary>
/// A message the host has to send: to one player, or to every player when the player number is zero. A message
/// that must arrive is sent reliably; one that the next one replaces is not.
/// </summary>
public sealed record Outgoing(int PlayerId, bool IsReliable, HostMessage Message);
