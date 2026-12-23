using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Xunit;

namespace KingdomZombies.Game.Tests.Engine;

/// <summary>
/// Marks a test that starts Godot. On a machine without Godot a plain test run skips the test with the setup hint.
/// A gate run (<c>-p:Strict=true</c>, and so CI) runs it and it fails, so a missing engine cannot hide.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class EngineFactAttribute : FactAttribute
{
    [SuppressMessage(
        "ApiDesign",
        "RS0030:Do not use banned APIs",
        Justification = "The one allowed skip: a machine without Godot cannot run an engine test. The gate never skips.")]
    public EngineFactAttribute(
        [CallerFilePath] string? sourceFilePath = null,
        [CallerLineNumber] int sourceLineNumber = -1)
        : base(sourceFilePath, sourceLineNumber)
    {
        if (GodotExecutable.Path is null && !GodotExecutable.IsRequired)
        {
            Skip = GodotExecutable.MissingMessage;
        }
    }
}
