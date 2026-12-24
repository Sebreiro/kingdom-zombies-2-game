using System.Linq;
using KingdomZombies.Core.Randomness;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Randomness;

public sealed class SeededRandomTests
{
    [Fact]
    public void NextBits_SameSeed_GivesSameSequence()
    {
        SeededRandom first = new(42);
        SeededRandom second = new(42);

        ulong[] left = [.. Enumerable.Range(0, 5).Select(_ => first.NextBits())];
        ulong[] right = [.. Enumerable.Range(0, 5).Select(_ => second.NextBits())];

        left.ShouldBe(right);
    }

    [Fact]
    public void NextInt_ManyDraws_StayBelowLimit()
    {
        SeededRandom random = new(7);

        int[] draws = [.. Enumerable.Range(0, 200).Select(_ => random.NextInt(3, 9))];

        draws.Min().ShouldBe(3);
        draws.Max().ShouldBe(8);
    }

    [Fact]
    public void NextFloat_ManyDraws_StayInUnitRange()
    {
        SeededRandom random = new(1);

        float[] draws = [.. Enumerable.Range(0, 200).Select(_ => random.NextFloat())];

        draws.ShouldAllBe(value => value >= 0f && value < 1f);
    }
}
