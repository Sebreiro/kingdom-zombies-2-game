namespace KingdomZombies.Core.Changes;

/// <summary>The things that happen in the world that a player should hear, see or be told.</summary>
public enum GameEventKind
{
    Shot,
    MeleeSwing,
    ZombieAttack,
    ZombieDied,
    SurvivorHurt,
    SurvivorDied,
    SurvivorArrived,
    PlayerTookOver,
    TreeStruck,
    TreeFell,
    BuildingFinished,
    BuildingDamaged,
    BuildingDestroyed,
    DayStarted,
    NightStarted,
    WaveStarted,
    AlarmRaised,
    AlarmStopped,
    FoodRanOut,
    CampLost,
}
