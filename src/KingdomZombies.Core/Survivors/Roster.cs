using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Randomness;

namespace KingdomZombies.Core.Survivors;

/// <summary>The living survivors of the camp.</summary>
public sealed class Roster
{
    private static readonly string[] _names =
    [
        "Ada", "Boris", "Clara", "Dmitri", "Elsa", "Felix", "Greta", "Hugo", "Irina", "Jonas", "Katya", "Leon",
        "Mira", "Nils", "Olga", "Pavel", "Rosa", "Stefan", "Tanya", "Viktor", "Wanda", "Yuri", "Zoya", "Anton",
        "Bella", "Emil", "Fiona", "Gleb", "Hanna", "Igor", "Lena", "Max", "Nora", "Oskar", "Petra", "Roman",
    ];

    private readonly Dictionary<int, Survivor> _survivors = [];
    private readonly IdSource _ids;
    private readonly SeededRandom _random;

    public Roster(IdSource ids, SeededRandom random)
    {
        _ids = ids;
        _random = random;
    }

    public IReadOnlyCollection<Survivor> All => _survivors.Values;

    public int Count => _survivors.Count;

    public Survivor Add(MapPoint position)
    {
        HashSet<string> taken = [.. _survivors.Values.Select(survivor => survivor.Name)];
        string[] free = [.. _names.Where(name => !taken.Contains(name))];
        string name = free.Length > 0 ? _random.Pick(free) : "Survivor " + (_survivors.Count + 1);
        Survivor survivor = new(_ids.Next(), name, _random.NextInt(1 << 20), position);
        _survivors.Add(survivor.Id, survivor);
        return survivor;
    }

    public Survivor? Find(int id)
    {
        return _survivors.GetValueOrDefault(id);
    }

    public void Remove(Survivor survivor)
    {
        _survivors.Remove(survivor.Id);
    }

    /// <summary>Returns a survivor no player is, picked at random, or null when every one is taken.</summary>
    public Survivor? FreeBody()
    {
        Survivor[] free = [.. _survivors.Values.Where(survivor => survivor.IsNpc && survivor.IsAlive)];
        return free.Length == 0 ? null : _random.Pick(free);
    }
}
