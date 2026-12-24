namespace KingdomZombies.Core.Camp;

/// <summary>Why a building cannot be placed or upgraded, or None when it can.</summary>
public enum PlacementProblem
{
    None,
    OutsideTheMap,
    GroundTaken,
    MainLevelTooLow,
    CannotAfford,
    AlreadyAtTop,
    StillBuilding,
    NotAllowed,
}
