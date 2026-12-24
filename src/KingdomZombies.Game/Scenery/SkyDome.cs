using Godot;
using KingdomZombies.Core.Daylight;

namespace KingdomZombies.Game.Scenery;

/// <summary>The sun, the moon, the sky and the fog. It shows the time of day the host reports.</summary>
public sealed partial class SkyDome : Node3D
{
    private static readonly Color _dayTop = new(0.2f, 0.42f, 0.78f);
    private static readonly Color _dayHorizon = new(0.62f, 0.72f, 0.8f);
    private static readonly Color _nightTop = new(0.008f, 0.012f, 0.035f);
    private static readonly Color _nightHorizon = new(0.03f, 0.045f, 0.085f);
    private static readonly Color _dayAmbient = new(0.6f, 0.64f, 0.7f);
    private static readonly Color _nightAmbient = new(0.1f, 0.13f, 0.22f);

    // Set in _Ready.
    private DirectionalLight3D _sun = null!;
    private DirectionalLight3D _moon = null!;
    private Godot.Environment _environment = null!;
    private ProceduralSkyMaterial _sky = null!;

    /// <summary>How bright the day is now, from 0 at night to 1 in full daylight.</summary>
    public float Daylight { get; private set; } = 1f;

    public override void _Ready()
    {
        _sky = new ProceduralSkyMaterial { GroundBottomColor = new Color(0.05f, 0.06f, 0.05f) };
        _environment = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Sky,
            Sky = new Sky { SkyMaterial = _sky },
            AmbientLightSource = Godot.Environment.AmbientSource.Color,
            TonemapMode = Godot.Environment.ToneMapper.Filmic,
            FogEnabled = true,
        };
        AddChild(new WorldEnvironment { Environment = _environment });
        _sun = new DirectionalLight3D { ShadowEnabled = true, DirectionalShadowMaxDistance = 90f, LightColor = new Color(1f, 0.95f, 0.85f) };
        _moon = new DirectionalLight3D { LightColor = new Color(0.55f, 0.65f, 1f), RotationDegrees = new Vector3(-55f, 140f, 0f) };
        AddChild(_sun);
        AddChild(_moon);
        Show(0.2f);
    }

    /// <summary>Shows a time of day: 0 is dawn, two thirds is dusk, 1 the next dawn.</summary>
    public void Show(float dayFraction)
    {
        bool isDay = dayFraction < DayClock.Dusk;
        float phase = isDay ? dayFraction / DayClock.Dusk : (dayFraction - DayClock.Dusk) / (1f - DayClock.Dusk);
        float height = Mathf.Sin(phase * Mathf.Pi);
        Daylight = isDay ? Mathf.Clamp(height * 5f, 0f, 1f) : 0f;
        _sun.RotationDegrees = new Vector3(-(8f + (62f * height)), Mathf.Lerp(-100f, 100f, phase), 0f);
        _sun.LightEnergy = 1.25f * Daylight;
        _sun.Visible = Daylight > 0.01f;
        _moon.LightEnergy = 0.34f * (1f - Daylight);
        _moon.Visible = Daylight < 0.99f;
        Color horizon = _nightHorizon.Lerp(_dayHorizon, Daylight);
        _sky.SkyTopColor = _nightTop.Lerp(_dayTop, Daylight);
        _sky.SkyHorizonColor = horizon;
        _sky.GroundHorizonColor = horizon;
        _environment.AmbientLightColor = _nightAmbient.Lerp(_dayAmbient, Daylight);
        _environment.AmbientLightEnergy = Mathf.Lerp(0.7f, 1f, Daylight);
        _environment.FogLightColor = horizon;
        _environment.FogDensity = Mathf.Lerp(0.012f, 0.0035f, Daylight);
    }
}
