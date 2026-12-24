using System;
using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Application.Messages;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Core.Health;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;

namespace KingdomZombies.Game.Bags;

/// <summary>Works out what the menu of an item offers: only what can be done with that item where it is.</summary>
internal static class MenuChoices
{
    private static readonly string[] _partNames = ["Head", "Thorax", "Stomach", "Left arm", "Right arm", "Left leg", "Right leg"];

    public static IReadOnlyList<MenuChoice> For(ItemPlace place, BagActions actions)
    {
        Item item = place.Item;
        int id = item.Id;
        ReachMap map = actions.Map;
        List<MenuChoice> choices = [];
        if (item.Template.Medical is not null)
        {
            choices.Add(new MenuChoice("Use on...", null, BodyParts(id, map.Health, actions)));
        }
        else if (item.Template.Provision is not null)
        {
            choices.Add(new MenuChoice("Use", () => actions.Use(id, BodyPart.Thorax)));
        }

        if (place.Address.Kind == StoreKind.EquipmentSlot && place.IsOwn && CanBeHeld((EquipmentSlot)place.Address.Index)
            && map.Holding != (EquipmentSlot)place.Address.Index)
        {
            var slot = (EquipmentSlot)place.Address.Index;
            choices.Add(new MenuChoice("Hold", () => actions.Hold(slot)));
        }

        if (item.Template.Slots.Count > 0)
        {
            choices.Add(new MenuChoice("Modify", () => actions.AskModify(id)));
        }

        choices.AddRange(ForMagazine(item, actions));
        if (place.Grid is not null && item.Count > 1)
        {
            int half = item.Count / 2;
            choices.Add(new MenuChoice($"Split off {half}", () => actions.Split(id, half)));
        }

        choices.Add(new MenuChoice("Drop", () => actions.Drop(id)));
        return choices;
    }

    private static bool CanBeHeld(EquipmentSlot slot)
    {
        return slot is EquipmentSlot.FirstWeapon or EquipmentSlot.SecondWeapon or EquipmentSlot.Sidearm or EquipmentSlot.Melee;
    }

    // A magazine can be emptied, and filled from the largest stack of every kind of loose round in reach that fits it.
    private static IEnumerable<MenuChoice> ForMagazine(Item item, BagActions actions)
    {
        if (item.Template.Magazine is not MagazineSpec magazine)
        {
            yield break;
        }

        int id = item.Id;
        if (item.Rounds.Count > 0)
        {
            yield return new MenuChoice("Unload", () => actions.Unload(id));
        }

        if (item.Rounds.Count >= magazine.Capacity)
        {
            yield break;
        }

        IEnumerable<Item> rounds = actions.Map.Items()
            .Select(place => place.Item)
            .Where(loose => loose.Template.Ammo?.Caliber == magazine.Caliber)
            .OrderByDescending(loose => loose.Count)
            .DistinctBy(loose => loose.Template.Id, StringComparer.Ordinal);
        foreach (Item loose in rounds)
        {
            int roundsId = loose.Id;
            yield return new MenuChoice($"Load from {loose.Template.Name} ({loose.Count})", () => actions.Load(id, roundsId));
        }
    }

    // One line per body part, with what is wrong with it, so the player sees where the item is needed.
    private static List<MenuChoice> BodyParts(int itemId, HealthData health, BagActions actions)
    {
        List<MenuChoice> parts = [];
        foreach (BodyPart part in Enum.GetValues<BodyPart>())
        {
            int index = (int)part;
            string state = "";
            if (index < health.Current.Count)
            {
                string bleeding = health.Bleeding[index] switch { 0 => "", 1 => ", bleeding", _ => ", bleeding heavily" };
                string fracture = health.Fractured[index] ? ", fractured" : "";
                state = $"   {health.Current[index]:0}/{health.Maximum[index]:0}{bleeding}{fracture}";
            }

            parts.Add(new MenuChoice(_partNames[index] + state, () => actions.Use(itemId, part)));
        }

        return parts;
    }
}
