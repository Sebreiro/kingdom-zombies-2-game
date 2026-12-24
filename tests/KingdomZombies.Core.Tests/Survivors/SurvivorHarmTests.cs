using System.Linq;
using KingdomZombies.Core.Health;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Survivors;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Survivors;

public sealed class SurvivorHarmTests
{
    private static readonly BodyPart[] _limbs = [BodyPart.LeftArm, BodyPart.RightArm, BodyPart.LeftLeg, BodyPart.RightLeg];

    [Fact]
    public void Maul_ManyBlows_BreakALimbNowAndThen()
    {
        GameWorld world = TestWorlds.Empty();
        int broken = 0;

        for (int blow = 0; blow < 400; blow++)
        {
            Survivor victim = TestWorlds.AddSurvivor(world, 0f, 8f);
            SurvivorHarm.Maul(world, victim, 5f);
            broken += _limbs.Count(victim.Health.IsFractured);
        }

        broken.ShouldBeInRange(4, 60);
    }
}
