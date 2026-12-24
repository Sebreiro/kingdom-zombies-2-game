using System;
using System.Linq;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Forest;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Loot;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Survivors;
using KingdomZombies.Core.Terrain;

namespace KingdomZombies.Core.Players;

/// <summary>What a player does to the camp and the world around: move, carry logs, build, give work, open things.</summary>
public static class PlayerWork
{
    private const float LogReach = 3f;
    private const float StashDropDistance = 7f;
    private const int AlarmFromMainLevel = 2;

    /// <summary>
    /// Puts the player's survivor where the player's own game says they are, and up on a tower when they say so
    /// and stand on one.
    /// </summary>
    public static void SetPose(
        GameWorld world, int playerId, MapPoint position, float facing, float pitch, SurvivorAct act, bool isElevated = false)
    {
        if (world.BodyOf(playerId) is not Survivor body)
        {
            return;
        }

        float limit = WorldMap.Metres - 1f;
        body.Position = new MapPoint(Math.Clamp(position.X, 1f, limit), Math.Clamp(position.Z, 1f, limit));
        body.Facing = facing;
        body.Pitch = pitch;
        body.Act = act;

        // A player is up only where a finished tower or command post stands under them: zombies leave them alone there.
        var cell = GridCell.At(body.Position);
        body.IsElevated = isElevated && world.Map.UseAt(cell) == CellUse.Building
            && world.Camp.Find(world.Map.OwnerAt(cell)) is { IsBuilt: true, Definition.Work: WorkStyle.Guard };
    }

    /// <summary>Takes the item of a gear slot into the player's hands.</summary>
    public static void Hold(GameWorld world, int playerId, EquipmentSlot slot)
    {
        if (world.BodyOf(playerId) is Survivor body)
        {
            body.Holding = slot;
            body.TouchGear();
        }
    }

    public static bool PickUpLog(GameWorld world, int playerId, int logId)
    {
        return world.BodyOf(playerId) is Survivor body && world.Woods.FindLog(logId) is Log log
            && world.Woods.CarriedBy(body.Id) is null && log.DistanceTo(body.Position) <= LogReach
            && world.Woods.PickUp(log, body.Id);
    }

    /// <summary>Puts down the log the player carries. Near the main building it goes into the stash as wood.</summary>
    public static bool DropLog(GameWorld world, int playerId)
    {
        if (world.BodyOf(playerId) is not Survivor body || world.Woods.CarriedBy(body.Id) is not Log log)
        {
            return false;
        }

        if (body.Position.DistanceTo(world.Camp.Main.Center) <= StashDropDistance)
        {
            world.Woods.Remove(log);
            world.Store(ItemIds.Wood, Woodland.WoodPerLog);
        }
        else
        {
            world.Woods.Drop(log, body.Position + MapPoint.FromAngle(body.Facing), body.Facing + (MathF.PI / 2f));
        }

        return true;
    }

    public static Building? Place(GameWorld world, int playerId, BuildingKind kind, GridCell origin, int quarterTurns)
    {
        return world.BodyOf(playerId) is null ? null : world.Camp.Place(kind, origin, quarterTurns);
    }

    public static bool Upgrade(GameWorld world, int playerId, int buildingId)
    {
        return world.BodyOf(playerId) is not null && world.Camp.Find(buildingId) is Building building
            && world.Camp.Upgrade(building);
    }

    public static bool Demolish(GameWorld world, int playerId, int buildingId)
    {
        return world.BodyOf(playerId) is not null && world.Camp.Find(buildingId) is Building building
            && world.Camp.Demolish(building, world.Items);
    }

    /// <summary>Chooses what a building makes.</summary>
    public static bool SetRecipe(GameWorld world, int playerId, int buildingId, int recipeIndex)
    {
        if (world.BodyOf(playerId) is null || world.Camp.Find(buildingId) is not Building building
            || recipeIndex < 0 || recipeIndex >= building.Definition.Recipes.Count
            || building.Definition.Recipes[recipeIndex].MinimumLevel > building.Level)
        {
            return false;
        }

        building.RecipeIndex = recipeIndex;
        world.Camp.Touch(building);
        return true;
    }

    /// <summary>
    /// Gives a survivor without a player a building to work in, or none. A new lumberjack without an axe takes one
    /// from the stash.
    /// </summary>
    public static bool Assign(GameWorld world, int playerId, int survivorId, int buildingId)
    {
        if (world.BodyOf(playerId) is null || world.Survivors.Find(survivorId) is not Survivor { IsNpc: true } worker)
        {
            return false;
        }

        Building? next = world.Camp.Find(buildingId);
        if (buildingId != 0 && (next is null || next.Workers.Count >= next.Stats.Workers))
        {
            return false;
        }

        if (world.Camp.Find(worker.WorkplaceId) is Building previous)
        {
            previous.RemoveWorker(worker.Id);
            world.Camp.Touch(previous);
        }

        worker.WorkplaceId = 0;
        Duty.End(world, worker);
        if (next is not null && next.AddWorker(worker.Id))
        {
            worker.WorkplaceId = next.Id;
            world.Camp.Touch(next);
            if (next.Definition.Work == WorkStyle.Lumber)
            {
                HandAxe(world, worker);
            }
        }

        return true;
    }

    /// <summary>Rings the alarm bell or stops it. The bell comes with the command post.</summary>
    public static bool SetAlarm(GameWorld world, int playerId, bool isRaised)
    {
        if (world.BodyOf(playerId) is null || world.Camp.MainLevel < AlarmFromMainLevel || world.Camp.IsAlarmRaised == isRaised)
        {
            return false;
        }

        world.Camp.IsAlarmRaised = isRaised;
        world.Changes.Happened(isRaised ? GameEventKind.AlarmRaised : GameEventKind.AlarmStopped, world.Camp.Main.Center);
        return true;
    }

    /// <summary>Opens a loot box or another survivor's gear for the player, or closes what is open with two zeros.</summary>
    public static bool Open(GameWorld world, int playerId, int boxId, int survivorId)
    {
        if (world.BodyOf(playerId) is not Survivor body || !world.Players.TryGetValue(playerId, out PlayerSeat? seat))
        {
            return false;
        }

        LootBox? box = world.Loot.Find(boxId);
        Survivor? other = world.Survivors.Find(survivorId);
        bool isBoxNear = box is not null && box.Position.DistanceTo(body.Position) <= ItemReach.OpenDistance;
        bool isOtherNear = other is { IsNpc: true } && other.Position.DistanceTo(body.Position) <= ItemReach.OpenDistance;
        seat.OpenBoxId = isBoxNear ? boxId : 0;
        seat.OpenSurvivorId = isOtherNear ? survivorId : 0;
        body.TouchGear();
        return (boxId == 0 || isBoxNear) && (survivorId == 0 || isOtherNear);
    }

    private static void HandAxe(GameWorld world, Survivor worker)
    {
        Item? held = worker.Equipment.In(EquipmentSlot.Melee);
        if (held?.Template.Id == ItemIds.Axe || world.Camp.Stash.Count(ItemIds.Axe) == 0)
        {
            return;
        }

        foreach (ItemGrid tab in world.Camp.Stash.Tabs)
        {
            Item? axe = tab.Placements.Select(placement => placement.Item).FirstOrDefault(item => item.Template.Id == ItemIds.Axe);
            if (axe is null || !tab.Remove(axe))
            {
                continue;
            }

            if (worker.Equipment.Unequip(EquipmentSlot.Melee) is Item old)
            {
                world.Camp.Stash.Add(old);
            }

            worker.Equipment.TryEquip(axe, EquipmentSlot.Melee);
            world.Camp.Stash.Touch();
            worker.TouchGear();
            return;
        }
    }
}
