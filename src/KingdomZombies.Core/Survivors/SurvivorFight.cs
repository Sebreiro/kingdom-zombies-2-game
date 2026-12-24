using System;
using KingdomZombies.Core.Ballistics;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Health;
using KingdomZombies.Core.Horde;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Randomness;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Terrain;
using KingdomZombies.Core.Weapons;

namespace KingdomZombies.Core.Survivors;

/// <summary>
/// How a survivor without a player fights. With a firearm that has rounds they shoot the nearest zombie they can
/// see, and miss more the further it is. Without one they meet a zombie that comes close with what is in their hand.
/// </summary>
internal static class SurvivorFight
{
    public const float RifleRange = 45f;
    public const float PistolRange = 25f;

    /// <summary>The share of a shot's hearing distance within which zombies turn toward it.</summary>
    public const float LureShare = 0.4f;

    private const float BrawlRange = 9f;
    private const float FistDamage = 10f;
    private const float ReloadSeconds = 3f;

    /// <summary>Fights for one tick. Returns false when there is nothing to fight, so the survivor goes on working.</summary>
    public static bool Engage(GameWorld world, Survivor survivor, Building? post, float seconds)
    {
        Errand errand = survivor.Errand;
        if (world.Horde.Count == 0)
        {
            errand.FoeId = 0;
            return false;
        }

        if (errand.ThinkCooldown <= 0f)
        {
            errand.ThinkCooldown = 0.3f;
            errand.GunSlot = SurvivorArms.ReadyGun(world, survivor);
            errand.FoeId = PickFoe(world, survivor, RangeOf(survivor, post))?.Id ?? 0;
        }

        if (world.Horde.Find(errand.FoeId) is not Zombie foe)
        {
            return false;
        }

        survivor.Facing = (foe.Position - survivor.Position).Angle;
        if (errand.GunSlot is EquipmentSlot slot && survivor.Equipment.In(slot) is Item gun)
        {
            survivor.Holding = slot;
            survivor.Act = SurvivorAct.Aim;
            if (errand.FireCooldown <= 0f)
            {
                PullTrigger(world, survivor, gun, foe, RangeOf(survivor, post));
            }

            return true;
        }

        return Brawl(world, survivor, foe, seconds);
    }

    private static float RangeOf(Survivor survivor, Building? post)
    {
        if (survivor.Errand.GunSlot is not EquipmentSlot slot)
        {
            return survivor.IsElevated ? 0f : BrawlRange;
        }

        float range = slot == EquipmentSlot.Sidearm ? PistolRange : RifleRange;
        return survivor.IsElevated && post is not null ? range * Math.Max(1f, post.Stats.Effect) : range;
    }

    private static Zombie? PickFoe(GameWorld world, Survivor survivor, float range)
    {
        Zombie? best = null;
        float bestDistance = range;
        bool needsLine = survivor.Errand.GunSlot is not null && !survivor.IsElevated;
        foreach (Zombie zombie in world.Horde.All)
        {
            float distance = zombie.Position.DistanceTo(survivor.Position);
            if (distance <= bestDistance && (!needsLine || Sight.CanShoot(world.Map, survivor.Position, zombie.Position)))
            {
                best = zombie;
                bestDistance = distance;
            }
        }

        return best;
    }

    private static void PullTrigger(GameWorld world, Survivor survivor, Item gun, Zombie foe, float range)
    {
        Errand errand = survivor.Errand;
        TriggerResult result = WeaponHandling.PullTrigger(gun, world.Random, out ItemTemplate? round);
        if (result == TriggerResult.Fired && round?.Ammo is AmmoSpec ammo)
        {
            errand.FireCooldown = world.Random.Range(0.45f, 0.9f);
            WeaponNumbers numbers = WeaponAssembly.Measure(gun);
            float distance = survivor.Position.DistanceTo(foe.Position);
            float muzzleSpeed = BulletFlight.MuzzleSpeed(ammo, numbers.VelocityPercent);
            world.Changes.Happened(new GameEvent(
                GameEventKind.Shot, survivor.Position, survivor.Id, BulletFlight.TracerSpeed(ammo, muzzleSpeed), foe.Position));
            world.Horde.Hear(survivor.Position, numbers.HearingDistance * LureShare);
            if (world.Random.Chance(HitChance(distance, range, numbers.SpreadMoa)))
            {
                float speed = BulletFlight.SpeedAfter(muzzleSpeed, BulletFlight.DragOf(ammo), distance);
                world.Horde.Shoot(world, foe, ammo, speed, PickPart(world.Random));
            }
        }
        else if (result == TriggerResult.Jammed)
        {
            WeaponHandling.ClearJam(gun);
            errand.FireCooldown = 1.5f;
        }
        else if (SurvivorArms.Reload(world, survivor, gun))
        {
            errand.FireCooldown = ReloadSeconds;
        }
        else
        {
            errand.GunSlot = null;
            errand.FireCooldown = 0.5f;
        }

        survivor.TouchGear();
    }

    private static float HitChance(float distance, float range, float spreadMoa)
    {
        float byDistance = Math.Clamp(0.9f - (0.75f * distance / Math.Max(1f, range)), 0.12f, 0.9f);
        return byDistance * Math.Clamp(1.15f - (spreadMoa / 20f), 0.6f, 1.1f);
    }

    private static BodyPart PickPart(SeededRandom random)
    {
        int roll = random.NextInt(100);
        return roll < 15 ? BodyPart.Head : roll < 70 ? BodyPart.Thorax : roll < 90 ? BodyPart.Stomach : BodyPart.LeftLeg;
    }

    private static bool Brawl(GameWorld world, Survivor survivor, Zombie foe, float seconds)
    {
        if (survivor.IsElevated)
        {
            return false;
        }

        Errand errand = survivor.Errand;
        MeleeSpec? melee = survivor.Equipment.In(EquipmentSlot.Melee)?.Template.Melee;
        survivor.Holding = EquipmentSlot.Melee;
        if (!Travel.Go(world, survivor, foe.Position, (melee?.Reach ?? 1.3f) * 0.9f, Travel.RunSpeed, seconds))
        {
            return true;
        }

        survivor.Act = SurvivorAct.Melee;
        if (errand.FireCooldown <= 0f)
        {
            errand.FireCooldown = melee?.SwingSeconds ?? 0.8f;
            world.Changes.Happened(GameEventKind.MeleeSwing, survivor.Position, survivor.Id);
            BodyPart part = world.Random.Chance(0.2f) ? BodyPart.Head : BodyPart.Thorax;
            world.Horde.Wound(world, foe, melee?.Damage ?? FistDamage, part);
        }

        return true;
    }
}
