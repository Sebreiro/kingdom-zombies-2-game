using KingdomZombies.Application.Commands;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Players;
using KingdomZombies.Core.Simulation;

namespace KingdomZombies.Application.Sessions;

/// <summary>Turns what a player asks for into a change of the world, through the rules in Core.</summary>
internal static class CommandRouter
{
    public static void Apply(GameWorld world, int playerId, PlayerCommand command)
    {
        switch (command)
        {
            case PoseCommand pose when world.BodyOf(playerId)?.Id == pose.SurvivorId:
                PlayerWork.SetPose(world, playerId, new MapPoint(pose.X, pose.Z), pose.Facing, pose.Pitch, pose.Act, pose.IsElevated);
                break;
            case FireCommand fire:
                PlayerCombat.Fire(world, playerId, new MapPoint(fire.AimX, fire.AimZ), fire.Shot);
                break;
            case HitCommand hit:
                PlayerCombat.Land(world, playerId, hit.Shot, hit.ZombieId, hit.Part, hit.Distance);
                break;
            case SwingCommand swing:
                PlayerCombat.Swing(world, playerId, swing.Target, swing.TargetId, swing.Part, swing.Height);
                break;
            case ReloadCommand:
                PlayerCombat.Reload(world, playerId);
                break;
            case WeaponCommand weapon:
                PlayerCombat.Handle(world, playerId, weapon.Action);
                break;
            case HoldCommand hold:
                PlayerWork.Hold(world, playerId, hold.Slot);
                break;
            case UseCommand use:
                PlayerCombat.Use(world, playerId, use.ItemId, use.Part);
                break;
            default:
                ApplyToCamp(world, playerId, command);
                break;
        }
    }

    private static void ApplyToCamp(GameWorld world, int playerId, PlayerCommand command)
    {
        switch (command)
        {
            case LogCommand { LogId: 0 }:
                PlayerWork.DropLog(world, playerId);
                break;
            case LogCommand log:
                PlayerWork.PickUpLog(world, playerId, log.LogId);
                break;
            case PlaceCommand place:
                PlayerWork.Place(world, playerId, place.Kind, new GridCell(place.X, place.Z), place.QuarterTurns);
                break;
            case UpgradeCommand upgrade:
                PlayerWork.Upgrade(world, playerId, upgrade.BuildingId);
                break;
            case DemolishCommand demolish:
                PlayerWork.Demolish(world, playerId, demolish.BuildingId);
                break;
            case RecipeCommand recipe:
                PlayerWork.SetRecipe(world, playerId, recipe.BuildingId, recipe.RecipeIndex);
                break;
            case AssignCommand assign:
                PlayerWork.Assign(world, playerId, assign.SurvivorId, assign.BuildingId);
                break;
            case AlarmCommand alarm:
                PlayerWork.SetAlarm(world, playerId, alarm.IsRaised);
                break;
            case OpenCommand open:
                PlayerWork.Open(world, playerId, open.BoxId, open.SurvivorId);
                break;
            default:
                ApplyToItems(world, playerId, command);
                break;
        }
    }

    private static void ApplyToItems(GameWorld world, int playerId, PlayerCommand command)
    {
        switch (command)
        {
            case MoveItemCommand move:
                StoreAddress to = new(move.Kind, move.Owner, move.Index, move.Key ?? "");
                ItemMover.Move(world, playerId, move.ItemId, to, move.X, move.Y, move.IsRotated);
                break;
            case SplitCommand split:
                ItemMover.Split(world, playerId, split.ItemId, split.Count);
                break;
            case LoadMagazineCommand load:
                ItemMover.LoadMagazine(world, playerId, load.MagazineId, load.RoundsId);
                break;
            case UnloadMagazineCommand unload:
                ItemMover.UnloadMagazine(world, playerId, unload.MagazineId);
                break;
            default:
                break;
        }
    }
}
