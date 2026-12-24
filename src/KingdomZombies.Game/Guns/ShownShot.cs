using Godot;

namespace KingdomZombies.Game.Guns;

/// <summary>What there is to see of one shot: where the muzzle was, and where the empty case came out and how fast.</summary>
/// <param name="Muzzle">The place of the flash.</param>
/// <param name="Port">The place the case came out of.</param>
/// <param name="CaseVelocity">The way and the speed of the case.</param>
/// <param name="Caliber">The cartridge, which gives the case its size.</param>
/// <param name="IsQuiet">Whether a suppressor hides the flash.</param>
public readonly record struct ShownShot(Vector3 Muzzle, Vector3 Port, Vector3 CaseVelocity, string Caliber, bool IsQuiet);
