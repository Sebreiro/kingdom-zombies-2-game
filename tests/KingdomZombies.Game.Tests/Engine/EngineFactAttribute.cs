using System;
using System.Runtime.CompilerServices;
using Xunit;

namespace KingdomZombies.Game.Tests.Engine;

/// <summary>
/// Marks a test that starts Godot. On a machine without Godot the test is skipped with the setup hint; in CI it
/// runs and fails, so a missing engine cannot hide.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class EngineFactAttribute : FactAttribute
{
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
