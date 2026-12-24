using KingdomZombies.Core.Health;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Health;

public sealed class NeedsTests
{
    [Fact]
    public void Pass_WhileFed_CostsNoHealth()
    {
        Needs needs = new();

        float loss = needs.Pass(60f);

        loss.ShouldBe(0f);
        needs.Water.ShouldBeLessThan(Needs.Full);
    }

    [Fact]
    public void Pass_WaterRunsOut_CostsHealth()
    {
        Needs needs = new();
        needs.Pass(4000f);

        float loss = needs.Pass(10f);

        loss.ShouldBeGreaterThan(0f);
    }

    [Fact]
    public void Consume_Drink_RestoresWaterUpToFull()
    {
        Needs needs = new();
        needs.Pass(900f);

        needs.Consume(0f, 500f);

        needs.Water.ShouldBe(Needs.Full);
    }
}
