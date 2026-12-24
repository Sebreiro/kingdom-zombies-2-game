using System;
using KingdomZombies.Core.Items;

namespace KingdomZombies.Core.Weapons;

/// <summary>
/// How hard one shot throws a weapon as it is built and held now. Angles are in radians and the push in metres. How
/// a run of shots adds up is the work of <see cref="RecoilMotion"/>.
/// </summary>
/// <param name="Climb">How far the view goes up.</param>
/// <param name="Aside">The furthest the view goes to a side.</param>
/// <param name="Lean">The share of the way aside that always goes to the right, from 0 to 1.</param>
/// <param name="Push">How far the weapon comes back into the shoulder.</param>
/// <param name="Flip">How far the muzzle rises in the hands, over the view.</param>
/// <param name="Roll">How far the weapon twists about its barrel.</param>
public readonly record struct RecoilKick(float Climb, float Aside, float Lean, float Push, float Flip, float Roll)
{
    // The recoil numbers of a weapon turned into what one shot does to it.
    private const float ClimbPerPoint = 0.00019f;
    private const float AsidePerPoint = 0.00017f;
    private const float PushPerPoint = 0.0003f;
    private const float RollPerPoint = 0.0007f;

    // The sights at the eye bring the stock into the shoulder: the body takes a part of the kick.
    private const float AimedShare = 0.8f;

    // What a weapon that kicks as its numbers say weighs with a full magazine, in kilograms.
    private const float RifleWeight = 3.6f;
    private const float PistolWeight = 0.95f;

    // A rifle is held at two points and against the shoulder, a pistol only by the grip below its barrel.
    private const float RifleFlip = 1.4f;
    private const float PistolFlip = 4.5f;

    /// <summary>
    /// Works out the kick from the weapon, the numbers it has with its parts, the round, how steady the shooter
    /// holds it (1 standing with sound arms) and whether they aim.
    /// </summary>
    public static RecoilKick Of(WeaponSpec weapon, WeaponNumbers numbers, AmmoSpec round, float steadiness, bool isAimed)
    {
        bool isPistol = weapon.Kind == WeaponKind.Pistol;
        float usual = isPistol ? PistolWeight : RifleWeight;
        float weight = Math.Clamp(MathF.Sqrt(usual / Math.Max(0.1f, numbers.Weight)), 0.7f, 1.3f);
        float share = weight * (1f + (round.RecoilPercent / 100f)) * (isAimed ? AimedShare : 1f) / Math.Max(0.1f, steadiness);
        float climb = numbers.RecoilVertical * ClimbPerPoint * share;
        return new RecoilKick(
            climb,
            numbers.RecoilHorizontal * AsidePerPoint * share,
            weapon.RecoilLean,
            numbers.RecoilVertical * PushPerPoint * share,
            climb * (isPistol ? PistolFlip : RifleFlip),
            numbers.RecoilHorizontal * RollPerPoint * share);
    }
}
