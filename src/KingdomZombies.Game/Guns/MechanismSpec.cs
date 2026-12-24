using System;
using System.Collections.Generic;
using Godot;

namespace KingdomZombies.Game.Guns;

/// <summary>
/// What moves on the weapons of one family, and where the hands work it. Places are seen from the root of the model,
/// in which the muzzle points to +Z and the right side of the weapon is -X.
/// </summary>
internal sealed record MechanismSpec
{
    private static readonly MechanismSpec _ak = new()
    {
        Runners = ["bolt"],
        Travel = 0.078f,
        Port = new Vector3(-0.03f, 0.052f, 0.15f),
        HandleHold = new Vector3(-0.034f, 0.086f, 0.17f),
        HandleTurn = new Vector3(0.5f, 0f, 1.1f),
        CatchHold = new Vector3(-0.034f, 0.086f, 0.17f),
        MagazineRock = -0.5f,
        MagazineDrop = new Vector3(0f, -1f, 0.25f),
    };

    private static readonly MechanismSpec _ar = new()
    {
        Runners = ["bolt"],
        Handles = ["charging_handle", "charging_handle_extended"],
        Travel = 0.072f,
        IsShortening = true,
        LocksOpen = true,
        Port = new Vector3(-0.03f, 0.05f, 0.11f),
        HandleHold = new Vector3(0.012f, 0.112f, -0.035f),
        HandleTurn = new Vector3(0.95f, 0f, 0f),
        CatchHold = new Vector3(0.034f, 0.062f, 0.07f),
        MagazineDrop = new Vector3(0f, -1f, 0.06f),
    };

    private static readonly MechanismSpec _pistol = new()
    {
        Runners = ["slide", "sight_iron"],
        Travel = 0.042f,
        LocksOpen = true,
        Port = new Vector3(-0.02f, 0.045f, 0.07f),
        HandleHold = new Vector3(0f, 0.082f, 0f),
        HandleTurn = new Vector3(0.95f, 0f, 0f),
        CatchHold = new Vector3(0f, 0.082f, 0f),
        MagazineDrop = new Vector3(0f, -1f, -0.35f),
    };

    /// <summary>The nodes that run back and forth with every shot.</summary>
    public required IReadOnlyList<string> Runners { get; init; }

    /// <summary>The nodes that only a hand draws back.</summary>
    public IReadOnlyList<string> Handles { get; init; } = [];

    /// <summary>How far they run, in metres.</summary>
    public required float Travel { get; init; }

    /// <summary>Whether the runner goes back into the receiver: it is then drawn shorter instead of further back.</summary>
    public bool IsShortening { get; init; }

    /// <summary>Whether the last shot leaves the weapon open.</summary>
    public bool LocksOpen { get; init; }

    /// <summary>Where the cases come out.</summary>
    public required Vector3 Port { get; init; }

    /// <summary>Where a hand is that works the action, and how it is turned.</summary>
    public required Vector3 HandleHold { get; init; }

    public required Vector3 HandleTurn { get; init; }

    public required Vector3 CatchHold { get; init; }

    /// <summary>How far a magazine is rocked about its front edge before it comes out, in radians.</summary>
    public float MagazineRock { get; init; }

    /// <summary>The way a magazine comes out.</summary>
    public required Vector3 MagazineDrop { get; init; }

    public static MechanismSpec Of(string family)
    {
        return family.EndsWith("ak", StringComparison.Ordinal) ? _ak : family.EndsWith("ar", StringComparison.Ordinal) ? _ar : _pistol;
    }
}
