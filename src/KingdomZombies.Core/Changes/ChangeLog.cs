using System.Collections.Generic;

namespace KingdomZombies.Core.Changes;

/// <summary>
/// What changed in the world since it was last read: the buildings, trees, logs and loot boxes that are no longer
/// what a player was told, and the events that happened. The session reads it after each tick, tells the players
/// and clears it. A number listed here whose thing no longer exists means the thing is gone.
/// </summary>
public sealed class ChangeLog
{
    private readonly HashSet<int> _buildings = [];
    private readonly HashSet<int> _trees = [];
    private readonly HashSet<int> _logs = [];
    private readonly HashSet<int> _lootBoxes = [];
    private readonly List<GameEvent> _events = [];

    public IReadOnlyCollection<int> Buildings => _buildings;

    public IReadOnlyCollection<int> Trees => _trees;

    public IReadOnlyCollection<int> Logs => _logs;

    public IReadOnlyCollection<int> LootBoxes => _lootBoxes;

    public IReadOnlyList<GameEvent> Events => _events;

    public bool IsEmpty => _buildings.Count + _trees.Count + _logs.Count + _lootBoxes.Count + _events.Count == 0;

    public void Building(int id)
    {
        _buildings.Add(id);
    }

    public void Tree(int id)
    {
        _trees.Add(id);
    }

    public void Log(int id)
    {
        _logs.Add(id);
    }

    public void LootBox(int id)
    {
        _lootBoxes.Add(id);
    }

    public void Happened(GameEvent gameEvent)
    {
        _events.Add(gameEvent);
    }

    public void Happened(GameEventKind kind, Geometry.MapPoint position, int subject = 0, int value = 0)
    {
        _events.Add(new GameEvent(kind, position, subject, value));
    }

    public void Clear()
    {
        _buildings.Clear();
        _trees.Clear();
        _logs.Clear();
        _lootBoxes.Clear();
        _events.Clear();
    }
}
