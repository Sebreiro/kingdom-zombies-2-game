using System;
using System.Linq;
using Godot;
using KingdomZombies.Application.Commands;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Core.Health;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Game.Lan;
using KingdomZombies.Game.Sound;

namespace KingdomZombies.Game.Bags;

/// <summary>
/// What the player does with items on the inventory screen. It remembers the item the mouse carries by its number
/// and turns clicks into commands for the host. Nothing moves here: the host moves the item and the mirror then
/// shows it, and a move the host refuses simply changes nothing.
/// </summary>
internal sealed class BagActions
{
    private readonly GameLink _link;
    private readonly SoundBank _sounds;

    public BagActions(GameLink link, SoundBank sounds)
    {
        _link = link;
        _sounds = sounds;
        Map = new ReachMap(link.Client);
    }

    public ReachMap Map { get; private set; }

    /// <summary>The item the mouse carries, where the mirror has it now, or null.</summary>
    public ItemPlace? Carried { get; private set; }

    /// <summary>Whether the carried item is turned a quarter.</summary>
    public bool IsRotated { get; private set; }

    public bool IsCarrying => Carried is not null;

    public int CarriedId => Carried?.Item.Id ?? 0;

    /// <summary>The stash tab the screen shows, so an item sent to the stash lands where the player looks.</summary>
    public int ShownTab { get; set; }

    /// <summary>Where the mouse is on the screen, as its last event said.</summary>
    public Vector2 Pointer { get; set; }

    /// <summary>Called when the carried item changed, so the panels draw again.</summary>
    public Action? Changed { get; set; }

    /// <summary>Called when the player asks for the menu of an item, with the place of the mouse on the screen.</summary>
    public Action<ItemPlace, Vector2>? MenuAsked { get; set; }

    /// <summary>Called when the player wants to fit parts to an item.</summary>
    public Action<int>? ModifyAsked { get; set; }

    /// <summary>Takes a new reading of the mirror and finds the carried item in it again.</summary>
    public void Refresh(ReachMap map)
    {
        Map = map;
        if (Carried is not null)
        {
            Carried = map.Find(Carried.Item.Id);
        }
    }

    /// <summary>Tells whether the carried item seems to fit with its top left corner on a cell.</summary>
    public bool CanPut(ShownGrid target, int x, int y)
    {
        if (Carried?.Item is not Item item || Gear.GridsIn(item).Contains(target.Grid))
        {
            return false;
        }

        // The host joins stacks when the item is put on another one, and refuses any other item in the way.
        if (target.Grid.At(x, y)?.Item is Item other && !ReferenceEquals(other, item))
        {
            return other.Template == item.Template && item.Template.IsStackable && other.Count < item.Template.MaxStack;
        }

        return target.Grid.CanPlace(item, x, y, IsRotated);
    }

    /// <summary>Tells whether the carried item seems to fit into a gear slot.</summary>
    public bool CanWear(Equipment wearer, EquipmentSlot slot)
    {
        return Carried?.Item is Item item && wearer.CanEquip(item, slot);
    }

    /// <summary>A click on an item that lies or is worn somewhere: picks it up, or sends it to the other side.</summary>
    public void Take(ItemPlace place, bool isQuick)
    {
        if (isQuick)
        {
            SendToOtherSide(place);
            return;
        }

        Carried = place;
        IsRotated = place.IsRotated;
        Click();
        Changed?.Invoke();
    }

    /// <summary>A click on a cell with an item in the hand: puts the item there.</summary>
    public void PutInCells(ShownGrid target, int x, int y)
    {
        if (Carried is not ItemPlace from)
        {
            return;
        }

        bool isOwnPlace = ReferenceEquals(from.Grid, target.Grid) && from.X == x && from.Y == y && from.IsRotated == IsRotated;
        if (!isOwnPlace)
        {
            Move(from.Item.Id, target.Address, x, y, IsRotated);
        }

        Cancel();
    }

    /// <summary>A click on a gear slot with an item in the hand: wears the item.</summary>
    public void PutInSlot(int survivorId, EquipmentSlot slot)
    {
        if (Carried is not ItemPlace from)
        {
            return;
        }

        StoreAddress to = new(StoreKind.EquipmentSlot, survivorId, (int)slot);
        if (from.Address != to)
        {
            Move(from.Item.Id, to);
        }

        Cancel();
    }

    /// <summary>A click outside every panel with an item in the hand: drops the item on the ground.</summary>
    public void PutOnGround()
    {
        if (Carried is ItemPlace from)
        {
            Drop(from.Item.Id);
            Cancel();
        }
    }

    /// <summary>Turns the carried item a quarter.</summary>
    public void Rotate()
    {
        if (Carried?.Item.Template is ItemTemplate template && template.Width != template.Height)
        {
            IsRotated = !IsRotated;
            Changed?.Invoke();
        }
    }

    /// <summary>Lets go of the carried item. It stays where it was.</summary>
    public void Cancel()
    {
        if (Carried is not null)
        {
            Carried = null;
            Changed?.Invoke();
        }
    }

    public void AskMenu(ItemPlace place, Vector2 at)
    {
        MenuAsked?.Invoke(place, at);
    }

    public void AskModify(int itemId)
    {
        ModifyAsked?.Invoke(itemId);
    }

    public void Use(int itemId, BodyPart part)
    {
        Send(new UseCommand(itemId, part));
    }

    public void Split(int itemId, int count)
    {
        Send(new SplitCommand(itemId, count));
    }

    public void Load(int magazineId, int roundsId)
    {
        Send(new LoadMagazineCommand(magazineId, roundsId));
    }

    public void Unload(int magazineId)
    {
        Send(new UnloadMagazineCommand(magazineId));
    }

    public void Hold(EquipmentSlot slot)
    {
        Send(new HoldCommand(slot));
    }

    public void Drop(int itemId)
    {
        Move(itemId, new StoreAddress(StoreKind.Ground));
    }

    /// <summary>Fits a part into a slot of a weapon or of another part.</summary>
    public void Fit(int partId, int holderId, string slotId)
    {
        Move(partId, new StoreAddress(StoreKind.PartSlot, holderId, 0, slotId));
    }

    /// <summary>
    /// Says where a part taken off a weapon goes: the stash when the player stands at it, else the first place with
    /// room on the player. Returns null when there is none.
    /// </summary>
    public StoreAddress? HomeFor(Item part)
    {
        return Map.HasStash ? new StoreAddress(StoreKind.StashTab, 0, -1) : Map.RoomFor(part, isOwnSide: true);
    }

    /// <summary>Moves an item to a place, into the first room there unless a cell is named.</summary>
    public void Move(int itemId, StoreAddress to, int x = -1, int y = 0, bool isRotated = false)
    {
        Send(new MoveItemCommand(itemId, to.Kind, to.Owner, to.Index, to.Key, x, y, isRotated));
    }

    // Own gear goes to the store in reach, and what lies in the store comes to the player.
    private void SendToOtherSide(ItemPlace place)
    {
        if (Map.RoomFor(place.Item, !place.IsOwn, ShownTab) is StoreAddress to)
        {
            Move(place.Item.Id, to);
        }
    }

    private void Send(PlayerCommand command)
    {
        _link.Send(command);
        Click();
    }

    private void Click()
    {
        _sounds.Play("click", -14f);
    }
}
