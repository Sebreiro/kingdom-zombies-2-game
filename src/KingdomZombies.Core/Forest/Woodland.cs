using System;
using System.Collections.Generic;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Terrain;

namespace KingdomZombies.Core.Forest;

/// <summary>
/// The trees and the logs. An axe blow leaves a cut where it landed; a trunk cut through falls away from the last
/// blow and becomes three logs and a stump, and the stump grows back.
/// </summary>
public sealed class Woodland
{
    public const int LogsPerTree = 3;

    /// <summary>The wood one log is worth in the stash.</summary>
    public const int WoodPerLog = 6;

    public const float FallSeconds = 2.4f;

    public const float RegrowSeconds = 3600f;

    private const float FirstLogDistance = 2f;
    private const float LogSpacing = 2.3f;

    private readonly Dictionary<int, WoodTree> _trees = [];
    private readonly Dictionary<int, Log> _logs = [];
    private readonly List<WoodTree> _changing = [];
    private readonly WorldMap _map;
    private readonly IdSource _ids;
    private readonly ChangeLog _changes;

    public Woodland(WorldMap map, IdSource ids, ChangeLog changes)
    {
        _map = map;
        _ids = ids;
        _changes = changes;
    }

    public IReadOnlyCollection<WoodTree> Trees => _trees.Values;

    public IReadOnlyCollection<Log> Logs => _logs.Values;

    public WoodTree? FindTree(int id)
    {
        return _trees.GetValueOrDefault(id);
    }

    public Log? FindLog(int id)
    {
        return _logs.GetValueOrDefault(id);
    }

    /// <summary>Puts a tree on a free cell. Returns null when the cell is taken.</summary>
    public WoodTree? Plant(GridCell cell, MapPoint position, int variant, float scale)
    {
        if (_map.UseAt(cell) != CellUse.Free)
        {
            return null;
        }

        WoodTree tree = new(_ids.Next(), cell, position, variant, scale);
        _trees.Add(tree.Id, tree);
        _map.Set(cell, CellUse.Tree, tree.Id);
        return tree;
    }

    /// <summary>
    /// Lands a blow on a standing tree from where the striker stands. Returns false when the tree is not standing.
    /// </summary>
    public bool Strike(WoodTree tree, MapPoint from, float height, float power)
    {
        if (tree.Stage != TreeStage.Standing)
        {
            return false;
        }

        float side = (from - tree.Position).Angle;
        bool isThrough = tree.Cut(new AxeCut(side, Math.Clamp(height, 0.3f, 1.7f)), power);
        _changes.Tree(tree.Id);
        _changes.Happened(GameEventKind.TreeStruck, tree.Position, tree.Id);
        if (isThrough)
        {
            tree.Fall(side + MathF.PI, FallSeconds);
            _map.Set(tree.Cell, CellUse.Stump, tree.Id);
            _changing.Add(tree);
            _changes.Happened(GameEventKind.TreeFell, tree.Position, tree.Id);
        }

        return true;
    }

    /// <summary>Lets falling trees land and stumps grow.</summary>
    public void Pass(float seconds)
    {
        for (int index = _changing.Count - 1; index >= 0; index--)
        {
            WoodTree tree = _changing[index];
            tree.Countdown -= seconds;
            if (tree.Countdown > 0f)
            {
                continue;
            }

            if (tree.Stage == TreeStage.Falling)
            {
                Land(tree);
            }
            else
            {
                Regrow(tree);
                _changing.RemoveAt(index);
            }
        }
    }

    /// <summary>Gives a lying log to a survivor. Returns false when someone has it already.</summary>
    public bool PickUp(Log log, int survivorId)
    {
        if (log.CarrierId != 0)
        {
            return false;
        }

        log.CarrierId = survivorId;
        _changes.Log(log.Id);
        return true;
    }

    public void Drop(Log log, MapPoint position, float angle)
    {
        log.CarrierId = 0;
        log.Position = position;
        log.Angle = angle;
        _changes.Log(log.Id);
    }

    public void Remove(Log log)
    {
        _logs.Remove(log.Id);
        _changes.Log(log.Id);
    }

    /// <summary>Returns the log a survivor carries, or null.</summary>
    public Log? CarriedBy(int survivorId)
    {
        foreach (Log log in _logs.Values)
        {
            if (log.CarrierId == survivorId)
            {
                return log;
            }
        }

        return null;
    }

    private void Land(WoodTree tree)
    {
        var along = MapPoint.FromAngle(tree.FallAngle);
        for (int index = 0; index < LogsPerTree; index++)
        {
            MapPoint position = tree.Position + (along * (FirstLogDistance + (index * LogSpacing)));
            Log log = new(_ids.Next(), position, tree.FallAngle);
            _logs.Add(log.Id, log);
            _changes.Log(log.Id);
        }

        tree.BecomeStump(RegrowSeconds);
        _changes.Tree(tree.Id);
    }

    private void Regrow(WoodTree tree)
    {
        if (_map.UseAt(tree.Cell) == CellUse.Stump && _map.OwnerAt(tree.Cell) == tree.Id)
        {
            tree.Regrow();
            _map.Set(tree.Cell, CellUse.Tree, tree.Id);
        }
        else
        {
            _trees.Remove(tree.Id);
        }

        _changes.Tree(tree.Id);
    }
}
