using System;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Survivors;

namespace KingdomZombies.Core.Simulation;

/// <summary>
/// The camp a game starts with: a campfire, three tents, six survivors and a stash with enough to get through the
/// first days.
/// </summary>
public static class CampStart
{
    public const int Population = 6;

    private const float MorningShare = 0.03f;

    private static readonly (string Item, int Count)[] _stock =
    [
        (ItemIds.Wood, 40), (ItemIds.Scrap, 20), (ItemIds.Cloth, 20), (ItemIds.Food, 40), (ItemIds.Water, 14),
        (ItemIds.Parts, 4), (ItemIds.Bandage, 4), (ItemIds.Splint, 1), (ItemIds.SmallKit, 1), (ItemIds.Axe, 3),
        (ItemIds.Hammer, 2), (ItemIds.Bat, 1), ("9x19_fmj", 60), ("762x39_fmj", 60), ("556x45_fmj", 60),
    ];

    // One loaded rifle of each family, for the first players who want more than a pistol.
    private static readonly string[] _rifles = ["akm", "m4"];

    public static void Build(GameWorld world)
    {
        GridCell main = GameWorld.MainOrigin;
        world.Camp.PlaceFinished(BuildingKind.Tent, main.Offset(-5, 1), 1);
        world.Camp.PlaceFinished(BuildingKind.Tent, main.Offset(6, 1), 3);
        world.Camp.PlaceFinished(BuildingKind.Tent, main.Offset(0, -5), 0);
        for (int index = 0; index < Population; index++)
        {
            MapPoint place = world.StashPoint + new MapPoint(0f, 3f)
                + (MapPoint.FromAngle(index * MathF.Tau / Population) * 3.5f);
            Survivor survivor = world.Survivors.Add(place);
            survivor.Equipment.TryEquip(world.Items.Create(ItemIds.Knife), EquipmentSlot.Melee);
        }

        foreach ((string item, int count) in _stock)
        {
            world.Store(item, count);
        }

        foreach (string rifle in _rifles)
        {
            world.Camp.Stash.Add(world.Items.Build(WeaponBuilds.Of(rifle)));
        }

        world.Clock.SetFraction(MorningShare);
    }

    /// <summary>Gives the survivor a player starts as a pistol, two magazines, an axe and dressings.</summary>
    public static void GiveStarterKit(GameWorld world, Survivor survivor)
    {
        Equipment equipment = survivor.Equipment;
        ItemFactory items = world.Items;
        if (equipment.In(EquipmentSlot.Sidearm) is null)
        {
            equipment.TryEquip(items.Build(WeaponBuilds.Of("p9")), EquipmentSlot.Sidearm);
        }

        if (equipment.In(EquipmentSlot.Rig) is null)
        {
            equipment.TryEquip(items.Create("rig_belt"), EquipmentSlot.Rig);
        }

        if (equipment.Unequip(EquipmentSlot.Melee) is Item old)
        {
            world.Camp.Stash.Add(old);
        }

        equipment.TryEquip(items.Create(ItemIds.Axe), EquipmentSlot.Melee);
        ItemBlueprint magazine = new("p9_mag_15") { Rounds = "9x19_fmj" };
        Gear.TryStow(equipment, items.Build(magazine));
        Gear.TryStow(equipment, items.Build(magazine));
        Gear.TryStow(equipment, items.Create(ItemIds.Bandage));
        Gear.TryStow(equipment, items.Create(ItemIds.Bandage));
        survivor.Holding = EquipmentSlot.Sidearm;
        survivor.TouchGear();
    }
}
