using Godot;
using KingdomZombies.Core.Health;
using KingdomZombies.Game.Scenery;

namespace KingdomZombies.Game.Guns;

/// <summary>Tells which part of a body a hit landed on, from where on its collider the hit is.</summary>
internal static class HitZones
{
    public static BodyPart PartAt(TargetBody body, Vector3 hit)
    {
        float height = 1.8f;
        foreach (Node child in body.GetChildren())
        {
            if (child is CollisionShape3D { Shape: CapsuleShape3D capsule })
            {
                height = capsule.Height;
            }
        }

        Vector3 local = body.GlobalTransform.AffineInverse() * hit;
        float share = local.Y / height;
        bool isLeft = local.X > 0f;
        if (share > 0.84f)
        {
            return BodyPart.Head;
        }

        if (share > 0.47f)
        {
            bool isArm = Mathf.Abs(local.X) > height * 0.115f;
            return isArm ? (isLeft ? BodyPart.LeftArm : BodyPart.RightArm) : (share > 0.62f ? BodyPart.Thorax : BodyPart.Stomach);
        }

        return isLeft ? BodyPart.LeftLeg : BodyPart.RightLeg;
    }
}
