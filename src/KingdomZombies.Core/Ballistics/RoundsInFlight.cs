using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Core.Items;

namespace KingdomZombies.Core.Ballistics;

/// <summary>
/// The rounds one player has fired that are still in the air. The player's game flies the bullet and says where it
/// landed; the host lands only a round it saw fired, and only once.
/// </summary>
public sealed class RoundsInFlight
{
    /// <summary>The seconds after which a round that has not landed is gone.</summary>
    public const float LongestSeconds = 6f;

    private readonly Dictionary<int, FiredRound> _rounds = [];

    public int Count => _rounds.Count;

    /// <summary>Remembers a round the player fired, under the number the player gave the shot.</summary>
    public void Add(int shot, AmmoSpec ammo, float muzzleSpeed, float now)
    {
        Forget(now);
        _rounds[shot] = new FiredRound(ammo, muzzleSpeed, now);
    }

    /// <summary>Takes the round of a shot out of the air. Returns null for a shot that is unknown or too old.</summary>
    public FiredRound? Take(int shot, float now)
    {
        Forget(now);
        return _rounds.Remove(shot, out FiredRound round) ? round : null;
    }

    private void Forget(float now)
    {
        if (_rounds.Count == 0)
        {
            return;
        }

        foreach (int old in _rounds.Where(entry => now - entry.Value.FiredAt > LongestSeconds).Select(entry => entry.Key).ToList())
        {
            _rounds.Remove(old);
        }
    }
}
