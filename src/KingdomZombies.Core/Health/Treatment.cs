using System;
using KingdomZombies.Core.Items;

namespace KingdomZombies.Core.Health;

/// <summary>Uses a medical item on a body part: it does everything it can there and pays for it in charges.</summary>
public static class Treatment
{
    /// <summary>Returns true when the item did something. An item with no charges left is used up.</summary>
    public static bool Apply(BodyHealth health, Item item, BodyPart part)
    {
        MedicalSpec? spec = item.Template.Medical;
        if (spec is null || !health.IsAlive || item.Charges <= 0f)
        {
            return false;
        }

        float before = item.Charges;
        if (spec.RestoreShare > 0f && health.IsLost(part) && Pay(item, 1f))
        {
            health.Restore(part, spec.RestoreShare);
        }

        if (health.Bleeding(part) == BleedLevel.Heavy && spec.HeavyBleedCost > 0f && Pay(item, spec.HeavyBleedCost))
        {
            health.StopBleeding(part);
        }
        else if (health.Bleeding(part) == BleedLevel.Light && spec.LightBleedCost > 0f && Pay(item, spec.LightBleedCost))
        {
            health.StopBleeding(part);
        }

        if (health.IsFractured(part) && spec.FractureCost > 0f && Pay(item, spec.FractureCost))
        {
            health.Splint(part);
        }

        if (spec.HealPerUse > 0f)
        {
            item.Charges -= health.Heal(part, Math.Min(spec.HealPerUse, item.Charges));
        }

        if (spec.PainReliefSeconds > 0f && Pay(item, 1f))
        {
            health.RelievePain(spec.PainReliefSeconds);
        }

        return item.Charges < before;
    }

    /// <summary>Picks the part this item helps most: a bleeding first, then a lost part, a fracture, the worst wound.</summary>
    public static BodyPart MostUrgent(BodyHealth health, MedicalSpec spec)
    {
        BodyPart best = BodyPart.Thorax;
        float bestScore = -1f;
        foreach (BodyPart part in Enum.GetValues<BodyPart>())
        {
            float score = Urgency(health, spec, part);
            if (score > bestScore)
            {
                bestScore = score;
                best = part;
            }
        }

        return best;
    }

    private static float Urgency(BodyHealth health, MedicalSpec spec, BodyPart part)
    {
        float score = 0f;
        if (health.Bleeding(part) == BleedLevel.Heavy && spec.HeavyBleedCost > 0f)
        {
            score += 1000f;
        }

        if (health.Bleeding(part) == BleedLevel.Light && spec.LightBleedCost > 0f)
        {
            score += 500f;
        }

        if (health.IsLost(part) && spec.RestoreShare > 0f)
        {
            score += 400f;
        }

        if (health.IsFractured(part) && spec.FractureCost > 0f)
        {
            score += 300f;
        }

        if (spec.HealPerUse > 0f && !health.IsLost(part))
        {
            score += health.Maximum(part) - health.Current(part);
        }

        return score;
    }

    private static bool Pay(Item item, float cost)
    {
        if (item.Charges < cost)
        {
            return false;
        }

        item.Charges -= cost;
        return true;
    }
}
