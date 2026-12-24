using KingdomZombies.Core.Inventory;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Inventory;

public sealed class BurdenTests
{
    [Theory]
    [InlineData(0f, 1f)]
    [InlineData(18f, 1f)]
    [InlineData(39f, 0.8f)]
    [InlineData(60f, 0.6f)]
    [InlineData(200f, 0.6f)]
    public void SpeedFactor_ForAWeight_FallsFromTheLightLoadToTheHeaviest(float kilograms, float expected)
    {
        float factor = Burden.SpeedFactor(kilograms);

        factor.ShouldBe(expected, 0.001f);
    }

    [Fact]
    public void StaminaFactor_ForAHeavyLoad_MakesSprintingCostMore()
    {
        float light = Burden.StaminaFactor(10f);
        float heavy = Burden.StaminaFactor(60f);

        light.ShouldBe(1f);
        heavy.ShouldBe(2f, 0.001f);
    }
}
