using Shouldly;
using Xunit;

namespace KingdomZombies.Game.Tests.Engine;

public sealed class GodotVersionTests
{
    [Theory]
    [InlineData("4.7.2", "4.7.2.stable.mono.official.ed1daf0bf")]
    [InlineData("4.8.0", "4.8.stable.mono.official.92bee43ad")]
    public void IsDotNetBuildOf_DotNetBuildOfTheSdkRelease_ReturnsTrue(string sdkVersion, string printedVersion)
    {
        GodotVersion.IsDotNetBuildOf(sdkVersion: sdkVersion, printedVersion: printedVersion).ShouldBeTrue();
    }

    [Theory]
    [InlineData("4.7.2", "4.7.2.stable.official.ed1daf0bf")]
    [InlineData("4.8.0", "4.8.stable.official.92bee43ad")]
    public void IsDotNetBuildOf_StandardBuild_ReturnsFalse(string sdkVersion, string printedVersion)
    {
        GodotVersion.IsDotNetBuildOf(sdkVersion: sdkVersion, printedVersion: printedVersion).ShouldBeFalse();
    }

    [Theory]
    [InlineData("4.7.2", "4.7.1.stable.mono.official.ed1daf0bf")]
    [InlineData("4.7.2", "4.7.20.stable.mono.official.ed1daf0bf")]
    [InlineData("4.7.2", "4.7.stable.mono.official.ed1daf0bf")]
    [InlineData("4.8.0", "4.8.1.stable.mono.official.92bee43ad")]
    [InlineData("4.8.0", "4.80.stable.mono.official.92bee43ad")]
    [InlineData("4.7.2", "4.7.2.rc1.mono.official.ed1daf0bf")]
    [InlineData("4.7.2", "")]
    public void IsDotNetBuildOf_AnotherRelease_ReturnsFalse(string sdkVersion, string printedVersion)
    {
        GodotVersion.IsDotNetBuildOf(sdkVersion: sdkVersion, printedVersion: printedVersion).ShouldBeFalse();
    }

    [Fact]
    public void Required_ReadFromTheGameProject_IsAVersionNumber()
    {
        GodotVersion.Required.ShouldMatch(@"^\d+\.\d+\.\d+$");
    }
}
