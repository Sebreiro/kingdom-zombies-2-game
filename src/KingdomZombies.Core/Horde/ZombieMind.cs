using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Forest;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Survivors;
using KingdomZombies.Core.Terrain;

namespace KingdomZombies.Core.Horde;

/// <summary>
/// What one zombie does in a tick. It goes for a survivor it can see, else toward a shot it heard, else a zombie of
/// the night walks on the camp and a zombie of the ruins stays near its home. Whatever it can break and that is in
/// its way, it breaks.
/// </summary>
internal static class ZombieMind
{
    private const float SightRadius = 26f;
    private const float KeepRadius = 40f;
    private const float LookAhead = 1.2f;
    private const float PathSeconds = 2.5f;
    private const float WanderRadius = 6f;

    public static void Step(GameWorld world, Zombie zombie, FlowField? field, float seconds)
    {
        zombie.AttackCooldown -= seconds;
        zombie.ThinkCooldown -= seconds;
        zombie.LureSeconds -= seconds;
        zombie.PathSeconds -= seconds;
        if (zombie.ThinkCooldown <= 0f)
        {
            zombie.TargetId = PickTarget(world, zombie)?.Id ?? 0;
            zombie.ThinkCooldown = 0.35f + (zombie.Id % 7 * 0.03f);
        }

        if (world.Survivors.Find(zombie.TargetId) is { IsAlive: true, IsElevated: false } target)
        {
            Chase(world, zombie, target, field, seconds);
        }
        else if (zombie.LureSeconds > 0f && zombie.Position.DistanceTo(zombie.LureTo) > 1.5f)
        {
            Advance(world, zombie, zombie.LureTo, field, seconds, isThroughRuins: false);
        }
        else if (zombie.IsWaveBorn)
        {
            FollowField(world, zombie, field, seconds);
        }
        else
        {
            Wander(world, zombie, seconds);
        }
    }

    private static Survivor? PickTarget(GameWorld world, Zombie zombie)
    {
        Survivor? best = null;
        float bestDistance = float.MaxValue;
        foreach (Survivor survivor in world.Survivors.All)
        {
            float distance = survivor.Position.DistanceTo(zombie.Position);
            float limit = survivor.Id == zombie.TargetId ? KeepRadius : SightRadius;
            if (survivor.IsAlive && !survivor.IsElevated && distance <= limit && distance < bestDistance)
            {
                best = survivor;
                bestDistance = distance;
            }
        }

        return best;
    }

    private static void Chase(GameWorld world, Zombie zombie, Survivor target, FlowField? field, float seconds)
    {
        if (zombie.Position.DistanceTo(target.Position) > zombie.Spec.Reach)
        {
            bool isInRuin = world.Map.UseAt(GridCell.At(target.Position)) == CellUse.Ruin;
            Advance(world, zombie, target.Position, field, seconds, isInRuin);
            return;
        }

        zombie.Facing = (target.Position - zombie.Position).Angle;
        zombie.Act = ZombieAct.Attack;
        if (zombie.AttackCooldown <= 0f)
        {
            zombie.AttackCooldown = zombie.Spec.AttackSeconds;
            world.Changes.Happened(GameEventKind.ZombieAttack, zombie.Position, zombie.Id);
            SurvivorHarm.Maul(world, target, zombie.Spec.Damage);
        }
    }

    // Goes straight for a point when the way is open, breaks what can be broken, and looks for a way around the rest.
    private static void Advance(GameWorld world, Zombie zombie, MapPoint goal, FlowField? field, float seconds, bool isThroughRuins)
    {
        var here = GridCell.At(zombie.Position);
        var next = GridCell.At(zombie.Position.MovedToward(goal, LookAhead));
        if (next == here || world.Map.IsOpenTo(next, Walker.Zombie)
            || (isThroughRuins && world.Map.UseAt(next) == CellUse.Ruin))
        {
            Move(world, zombie, goal, seconds);
        }
        else if (world.Map.IsBreakable(next))
        {
            Batter(world, zombie, next);
        }
        else if (zombie.IsWaveBorn && field?.NextFrom(here) is not null)
        {
            FollowField(world, zombie, field, seconds);
        }
        else
        {
            FollowPath(world, zombie, goal, seconds);
        }
    }

    private static void FollowField(GameWorld world, Zombie zombie, FlowField? field, float seconds)
    {
        if (field?.NextFrom(GridCell.At(zombie.Position)) is not GridCell next)
        {
            zombie.Act = ZombieAct.Idle;
        }
        else if (world.Map.IsOpenTo(next, Walker.Zombie))
        {
            Move(world, zombie, next.Center, seconds);
        }
        else if (world.Map.IsBreakable(next))
        {
            Batter(world, zombie, next);
        }
        else
        {
            zombie.Act = ZombieAct.Idle;
        }
    }

    private static void FollowPath(GameWorld world, Zombie zombie, MapPoint goal, float seconds)
    {
        if (zombie.PathSeconds <= 0f || zombie.PathIndex >= zombie.Path.Count)
        {
            zombie.Path = PathFinder.Find(world.Map, GridCell.At(zombie.Position), GridCell.At(goal), Walker.Zombie, 3000);
            zombie.PathIndex = 0;
            zombie.PathSeconds = PathSeconds;
        }

        if (zombie.PathIndex >= zombie.Path.Count)
        {
            zombie.Act = ZombieAct.Idle;
            return;
        }

        GridCell waypoint = zombie.Path[zombie.PathIndex];
        Move(world, zombie, waypoint.Center, seconds);
        if (Trunks.HasReached(world.Map, zombie.Position, waypoint, 0.4f))
        {
            zombie.PathIndex++;
        }
    }

    private static void Wander(GameWorld world, Zombie zombie, float seconds)
    {
        if (zombie.Position.DistanceTo(zombie.WanderTo) > 0.8f)
        {
            // A chase or a noise can leave a wall, a rock or a ruin between the zombie and its spot: it goes around.
            if (Sight.CanWalk(world.Map, zombie.Position, zombie.WanderTo, Walker.Zombie))
            {
                Move(world, zombie, zombie.WanderTo, seconds * 0.5f);
            }
            else
            {
                FollowPath(world, zombie, zombie.WanderTo, seconds * 0.5f);
                if (zombie.PathIndex >= zombie.Path.Count)
                {
                    // No way leads there: the zombie stays where it is.
                    zombie.WanderTo = zombie.Position;
                }
            }

            return;
        }

        zombie.Act = ZombieAct.Idle;
        if (world.Random.Chance(0.15f * seconds))
        {
            MapPoint spot = zombie.Home + (MapPoint.FromAngle(world.Random.Range(0f, 6.283f)) * world.Random.Range(1f, WanderRadius));
            if (Sight.CanWalk(world.Map, zombie.Position, spot, Walker.Zombie))
            {
                zombie.WanderTo = spot;
            }
        }
    }

    private static void Move(GameWorld world, Zombie zombie, MapPoint toward, float seconds)
    {
        MapPoint moved = zombie.Position.MovedToward(toward, zombie.Spec.Speed * seconds);
        zombie.Facing = (toward - zombie.Position).Angle;
        zombie.Position = Trunks.Around(world.Map, world.Woods, moved);
        zombie.Act = ZombieAct.Walk;
    }

    private static void Batter(GameWorld world, Zombie zombie, GridCell cell)
    {
        zombie.Facing = (cell.Center - zombie.Position).Angle;
        zombie.Act = ZombieAct.Attack;
        if (zombie.AttackCooldown > 0f || world.Camp.Find(world.Map.OwnerAt(cell)) is not Building building)
        {
            return;
        }

        zombie.AttackCooldown = zombie.Spec.AttackSeconds;
        world.Changes.Happened(GameEventKind.ZombieAttack, zombie.Position, zombie.Id);
        world.Changes.Happened(GameEventKind.BuildingDamaged, building.Center, building.Id);
        world.Camp.Damage(building, zombie.Spec.StructureDamage);
    }
}
