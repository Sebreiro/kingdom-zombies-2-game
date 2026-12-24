using System.Collections.Generic;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;

namespace KingdomZombies.Core.Loot;

/// <summary>Every loot box and every ruin of the map.</summary>
public sealed class LootField
{
    /// <summary>The model of a bag on the ground: what was dropped, and what a dead survivor carried.</summary>
    public const string GroundBag = "ground_bag";

    private const float PileReach = 1.5f;

    private readonly Dictionary<int, LootBox> _boxes = [];
    private readonly List<RuinSite> _sites = [];
    private readonly IdSource _ids;
    private readonly ChangeLog _changes;

    public LootField(IdSource ids, ChangeLog changes)
    {
        _ids = ids;
        _changes = changes;
    }

    public IReadOnlyCollection<LootBox> Boxes => _boxes.Values;

    public IReadOnlyList<RuinSite> Sites => _sites;

    public LootBox Add(string kind, MapPoint position, float angle, int width, int height, bool isTemporary = false)
    {
        LootBox box = new(_ids.Next(), kind, position, angle, new ItemGrid(width, height), isTemporary);
        _boxes.Add(box.Id, box);
        _changes.LootBox(box.Id);
        return box;
    }

    public void AddSite(RuinSite site)
    {
        _sites.Add(site);
    }

    public LootBox? Find(int id)
    {
        return _boxes.GetValueOrDefault(id);
    }

    /// <summary>Says that the contents of a box changed. An empty bag on the ground goes away.</summary>
    public void Touch(LootBox box)
    {
        if (box.IsTemporary && box.Grid.IsEmpty)
        {
            _boxes.Remove(box.Id);
        }

        _changes.LootBox(box.Id);
    }

    /// <summary>Returns the bag on the ground at a place, or puts a new one there.</summary>
    public LootBox PileAt(MapPoint position)
    {
        foreach (LootBox box in _boxes.Values)
        {
            if (box.IsTemporary && box.Position.DistanceTo(position) <= PileReach)
            {
                return box;
            }
        }

        return Add(GroundBag, position, 0f, 8, 8, isTemporary: true);
    }
}
