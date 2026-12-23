using Shouldly;
using Xunit;

namespace KingdomZombies.Game.Tests.Engine;

public sealed class GodotVersionTests
{
    [Fact]
    public void IsRequiredBuild_DotNetBuildOfRequiredVersion_ReturnsTrue()
    {
        string printedVersion = $"{GodotVersion.Required}.stable.mono.official.ed1daf0bf";

        GodotVersion.IsRequiredBuild(printedVersion).ShouldBeTrue();
    }

    [Fact]
    public void IsRequiredBuild_StandardBuildOfRequiredVersion_ReturnsFalse()
    {
        string printedVersion = $"{GodotVersion.Required}.stable.official.ed1daf0bf";

        GodotVersion.IsRequiredBuild(printedVersion).ShouldBeFalse();
    }

    [Theory]
    [InlineData("3.6.stable.mono.official.de2f0f147")]
    [InlineData("4.0.stable.mono.official.92bee43ad")]
    [InlineData("")]
    public void IsRequiredBuild_AnotherVersion_ReturnsFalse(string printedVersion)
    {
        GodotVersion.IsRequiredBuild(printedVersion).ShouldBeFalse();
    }

    [Fact]
    public void IsRequiredBuild_LongerVersionWithSameStart_ReturnsFalse()
    {
        string printedVersion = $"{GodotVersion.Required}0.stable.mono.official.ed1daf0bf";

        GodotVersion.IsRequiredBuild(printedVersion).ShouldBeFalse();
    }
}
