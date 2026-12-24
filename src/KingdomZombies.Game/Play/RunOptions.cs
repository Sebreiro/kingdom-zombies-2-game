using System;
using System.Globalization;
using System.Linq;
using KingdomZombies.Game.Lan;

namespace KingdomZombies.Game.Play;

/// <summary>
/// What the arguments after "--" ask of a run of the game. A person starts the game without any; the checks use
/// them, and docs/testing/engine-tests.md lists them.
/// </summary>
/// <param name="IsHost">"--host": host a game at once, with seed 1, instead of showing the menu.</param>
/// <param name="JoinAddress">"--join=address": join the game hosted there at once.</param>
/// <param name="Port">"--port=number": the port to host on or to join at.</param>
/// <param name="SkipSeconds">"--skip=seconds": how far the hosted world runs ahead before the game shows it.</param>
/// <param name="ShowsMenu">"--menu": the picture is one of the menu.</param>
/// <param name="SnapPath">"--snap=file": where to save a picture of the screen before the run ends.</param>
/// <param name="SnapSeconds">"--snap-after=seconds": when to take that picture.</param>
/// <param name="EndsOnWorld">"--quit-on-world": end the run soon after the world is shown.</param>
/// <param name="EndsWhenLeft">"--quit-when-left": end a hosted run once a guest has come and gone.</param>
public sealed record RunOptions(
    bool IsHost,
    string? JoinAddress,
    int Port,
    float SkipSeconds,
    bool ShowsMenu,
    string? SnapPath,
    double SnapSeconds,
    bool EndsOnWorld,
    bool EndsWhenLeft)
{
    public static RunOptions From(string[] arguments)
    {
        return new RunOptions(
            IsHost: Has(arguments, "--host"),
            JoinAddress: ValueOf(arguments, "--join="),
            Port: int.Parse(ValueOf(arguments, "--port=") ?? GameLink.DefaultPort.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture),
            SkipSeconds: float.Parse(ValueOf(arguments, "--skip=") ?? "0", CultureInfo.InvariantCulture),
            ShowsMenu: Has(arguments, "--menu"),
            SnapPath: ValueOf(arguments, "--snap="),
            SnapSeconds: double.Parse(ValueOf(arguments, "--snap-after=") ?? "3", CultureInfo.InvariantCulture),
            EndsOnWorld: Has(arguments, "--quit-on-world"),
            EndsWhenLeft: Has(arguments, "--quit-when-left"));
    }

    /// <summary>The value of the argument that starts with a name such as "--snap=", or null.</summary>
    public static string? ValueOf(string[] arguments, string name)
    {
        return arguments.FirstOrDefault(argument => argument.StartsWith(name, StringComparison.Ordinal))?[name.Length..];
    }

    private static bool Has(string[] arguments, string name)
    {
        return arguments.Contains(name, StringComparer.Ordinal);
    }
}
