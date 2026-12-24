using System;
using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Core.Ballistics;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Forest;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Health;
using KingdomZombies.Core.Horde;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Loot;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Survivors;
using KingdomZombies.Core.Weapons;

namespace KingdomZombies.Core.Players;

/// <summary>
/// What a player does with what is in their hands. The player's own game flies the bullet, works out what a shot or
/// a swing hit and says so; the rules here spend the round, wear the weapon and do the harm.
/// </summary>
public static class PlayerCombat
{
    private const float ReachSlack = 1.5f;
    private const float BuildSecondsPerPower = 0.25f;
    private const float MendPerPower = 3f;

    private static readonly MeleeSpec _fists = new() { Damage = 8f, Reach = 1.4f, SwingSeconds = 0.6f, ChopPower = 1f, BuildPower = 1f };

    /// <summary>
    /// Pulls the trigger of the firearm in the player's hands. The round is in the air from now on, under the number
    /// the player gave the shot, until <see cref="Land"/> says where it ended.
    /// </summary>
    public static TriggerResult Fire(GameWorld world, int playerId, MapPoint aim, int shot)
    {
        if (world.BodyOf(playerId) is not Survivor body || body.InHands is not Item { Template.Weapon: not null } gun)
        {
            return TriggerResult.Incomplete;
        }

        TriggerResult result = WeaponHandling.PullTrigger(gun, world.Random, out ItemTemplate? round);
        body.TouchGear();
        if (result != TriggerResult.Fired || round?.Ammo is not AmmoSpec ammo)
        {
            return result;
        }

        WeaponNumbers numbers = WeaponAssembly.Measure(gun);
        float speed = BulletFlight.MuzzleSpeed(ammo, numbers.VelocityPercent);
        world.Changes.Happened(new GameEvent(GameEventKind.Shot, body.Position, body.Id, BulletFlight.TracerSpeed(ammo, speed), aim));
        world.Horde.Hear(body.Position, numbers.HearingDistance * SurvivorFight.LureShare);
        world.Players[playerId].Flights.Add(shot, ammo, speed, world.Clock.Seconds);
        return result;
    }

    /// <summary>
    /// Lands a round the player fired on a zombie, after the distance it flew. The further it flew, the less of its
    /// speed it has left. Returns false for a round the host did not see fired, or that landed before.
    /// </summary>
    public static bool Land(GameWorld world, int playerId, int shot, int zombieId, BodyPart part, float distance)
    {
        if (!world.Players.TryGetValue(playerId, out PlayerSeat? seat)
            || seat.Flights.Take(shot, world.Clock.Seconds) is not FiredRound round)
        {
            return false;
        }

        if (world.Horde.Find(zombieId) is not Zombie zombie)
        {
            return false;
        }

        float speed = BulletFlight.SpeedAfter(round.MuzzleSpeed, BulletFlight.DragOf(round.Ammo), distance);
        world.Horde.Shoot(world, zombie, round.Ammo, speed, part);
        seat.Kills += zombie.IsAlive ? 0 : 1;
        return true;
    }

    /// <summary>Lands a swing of the hand weapon on a zombie, a tree or a building.</summary>
    public static void Swing(GameWorld world, int playerId, MeleeTarget target, int targetId, BodyPart part, float height)
    {
        if (world.BodyOf(playerId) is not Survivor body)
        {
            return;
        }

        MeleeSpec melee = body.Holding == EquipmentSlot.Melee ? body.InHands?.Template.Melee ?? _fists : _fists;
        float reach = melee.Reach + ReachSlack;
        world.Changes.Happened(GameEventKind.MeleeSwing, body.Position, body.Id);
        switch (target)
        {
            case MeleeTarget.Zombie when world.Horde.Find(targetId) is Zombie zombie
                && zombie.Position.DistanceTo(body.Position) <= reach:
                world.Horde.Wound(world, zombie, melee.Damage, part);
                world.Players[playerId].Kills += zombie.IsAlive ? 0 : 1;
                break;
            case MeleeTarget.Tree when world.Woods.FindTree(targetId) is WoodTree tree
                && tree.Position.DistanceTo(body.Position) <= reach:
                world.Woods.Strike(tree, body.Position, height, Math.Max(1f, melee.ChopPower));
                break;
            case MeleeTarget.Building when world.Camp.Find(targetId) is Building building
                && building.Center.DistanceTo(body.Position) <= reach + (Math.Max(building.Width, building.Depth) * 1.5f):
                Hammer(world, building, Math.Max(1f, melee.BuildPower));
                break;
            default:
                break;
        }
    }

    /// <summary>
    /// Swaps the magazine of the firearm in hand for the fullest one the player carries. Without a spare one, loose
    /// rounds go into the magazine that is fitted.
    /// </summary>
    public static bool Reload(GameWorld world, int playerId)
    {
        if (world.BodyOf(playerId) is not Survivor body || body.InHands is not Item { Template.Weapon: not null } gun)
        {
            return false;
        }

        Item? fitted = WeaponAssembly.MagazineOf(gun);
        IReadOnlyList<string> accepts = gun.Template.Slots.FirstOrDefault(slot => slot.Id == WeaponAssembly.MagazineSlot)?.Accepts ?? [];
        (ItemGrid Grid, Item Item)[] spares = [.. Gear.Stowed(body.Equipment).Where(entry =>
            entry.Item.Template.Magazine is not null && entry.Item.Rounds.Count > (fitted?.Rounds.Count ?? -1)
            && entry.Item.Template.Part!.Fittings.Any(accepts.Contains))];
        body.TouchGear();
        if (spares.Length == 0)
        {
            return fitted is not null && TopUp(body, gun, fitted);
        }

        (ItemGrid grid, Item spare) = spares.MaxBy(entry => entry.Item.Rounds.Count);
        grid.Remove(spare);
        if (!WeaponHandling.TrySwapMagazine(gun, spare, out Item? removed))
        {
            grid.TryAdd(spare);
            return false;
        }

        if (removed is not null && !grid.TryAdd(removed) && !Gear.TryStow(body.Equipment, removed))
        {
            LootBox pile = world.Loot.PileAt(body.Position);
            pile.Grid.TryAdd(removed);
            world.Loot.Touch(pile);
        }

        return true;
    }

    /// <summary>Does something to the weapon in hand that needs no target: clear a jam, change the fire mode, rack it.</summary>
    public static bool Handle(GameWorld world, int playerId, WeaponAction action)
    {
        if (world.BodyOf(playerId) is not Survivor body || body.InHands is not Item { Template.Weapon: not null } gun)
        {
            return false;
        }

        body.TouchGear();
        switch (action)
        {
            case WeaponAction.ClearJam:
                return WeaponHandling.ClearJam(gun);
            case WeaponAction.CycleFireMode:
                WeaponHandling.CycleFireMode(gun);
                return true;
            case WeaponAction.Chamber:
                return WeaponHandling.Chamber(gun);
            default:
                foreach (Item part in WeaponAssembly.PartsOf(gun).Where(part => part.Template.Part?.IsTactical == true))
                {
                    part.IsSwitchedOn = !part.IsSwitchedOn;
                }

                return true;
        }
    }

    /// <summary>Uses a dressing, a kit, food or drink the player can reach on the player.</summary>
    public static bool Use(GameWorld world, int playerId, int itemId, BodyPart part)
    {
        if (ItemReach.Of(world, playerId) is not ItemReach reach || reach.Find(itemId) is not ItemSpot spot)
        {
            return false;
        }

        Item item = spot.Item;
        Survivor body = reach.Body;
        if (item.Template.Medical is not null)
        {
            if (!Treatment.Apply(body.Health, item, part))
            {
                return false;
            }

            if (item.Charges <= 0f)
            {
                spot.Remove();
            }
        }
        else if (item.Template.Provision is ProvisionSpec provision)
        {
            body.Needs.Consume(provision.Energy, provision.Water);
            item.Count--;
            if (item.Count <= 0)
            {
                spot.Remove();
            }
        }
        else
        {
            return false;
        }

        reach.Touch();
        return true;
    }

    private static bool TopUp(Survivor body, Item gun, Item magazine)
    {
        int loaded = 0;
        string caliber = gun.Template.Weapon!.Caliber;
        foreach ((ItemGrid grid, Item item) in Gear.Stowed(body.Equipment).ToList())
        {
            if (item.Template.Ammo?.Caliber == caliber)
            {
                loaded += WeaponHandling.LoadRounds(magazine, item);
                if (item.Count <= 0)
                {
                    grid.Remove(item);
                }
            }
        }

        WeaponHandling.Chamber(gun);
        return loaded > 0;
    }

    private static void Hammer(GameWorld world, Building building, float power)
    {
        if (building.WorkLeft > 0f)
        {
            world.Camp.AddWork(building, power * BuildSecondsPerPower);
        }
        else if (building.Health < building.Stats.Health)
        {
            building.Health = Math.Min(building.Stats.Health, building.Health + (power * MendPerPower));
            world.Camp.Touch(building);
        }
    }
}
