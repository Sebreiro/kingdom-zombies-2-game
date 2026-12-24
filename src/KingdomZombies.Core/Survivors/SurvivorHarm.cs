using System;
using System.Linq;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Health;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Randomness;
using KingdomZombies.Core.Simulation;

namespace KingdomZombies.Core.Survivors;

/// <summary>What a zombie's blow does to a survivor: which part it lands on, what the armor takes, what bleeds.</summary>
public static class SurvivorHarm
{
    private const float ReductionPerClass = 0.13f;
    private const float MostReduction = 0.75f;
    private const float WearPerBlow = 1.5f;
    private const float FractureChance = 0.07f;

    private static readonly (BodyPart Part, int Weight)[] _spread =
    [
        (BodyPart.Thorax, 34), (BodyPart.Stomach, 16), (BodyPart.LeftArm, 15), (BodyPart.RightArm, 15),
        (BodyPart.LeftLeg, 8), (BodyPart.RightLeg, 8), (BodyPart.Head, 4),
    ];

    /// <summary>Lands one blow on a survivor. A survivor it kills leaves the camp.</summary>
    public static void Maul(GameWorld world, Survivor victim, float damage)
    {
        BodyPart part = PickPart(world.Random);
        Item? armor = ArmorOver(victim.Equipment, part);
        if (armor is null)
        {
            victim.Health.Damage(part, damage);
            Wound(victim.Health, part, world.Random);
        }
        else
        {
            float kept = 1f - Math.Min(MostReduction, ReductionPerClass * armor.Template.Armor!.ArmorClass);
            victim.Health.Damage(part, damage * kept);
            armor.Durability = Math.Max(0f, armor.Durability - WearPerBlow);
        }

        victim.TouchGear();
        world.Changes.Happened(GameEventKind.SurvivorHurt, victim.Position, victim.Id, (int)part);
        if (!victim.IsAlive)
        {
            world.Bury(victim);
        }
    }

    /// <summary>Returns the worn piece of armor that covers a body part and still holds, or null.</summary>
    public static Item? ArmorOver(Equipment equipment, BodyPart part)
    {
        return equipment.Slots.Values.FirstOrDefault(item =>
            item.Template.Armor is not null && item.Durability > 0f && item.Template.Armor.Covers.Contains(part));
    }

    private static void Wound(BodyHealth health, BodyPart part, SeededRandom random)
    {
        // Only an arm or a leg breaks: the health ignores the call for another part.
        if (random.Chance(FractureChance))
        {
            health.Fracture(part);
        }


        if (random.Chance(0.05f))
        {
            health.Bleed(part, BleedLevel.Heavy);
        }
        else if (random.Chance(0.22f))
        {
            health.Bleed(part, BleedLevel.Light);
        }
    }

    private static BodyPart PickPart(SeededRandom random)
    {
        int roll = random.NextInt(100);
        foreach ((BodyPart part, int weight) in _spread)
        {
            if (roll < weight)
            {
                return part;
            }

            roll -= weight;
        }

        return BodyPart.Thorax;
    }
}
