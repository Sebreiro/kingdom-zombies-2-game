using System.Text.Json.Serialization;

namespace KingdomZombies.Application.Commands;

/// <summary>Anything a player asks the host to do.</summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "t")]
[JsonDerivedType(typeof(PoseCommand), "pose")]
[JsonDerivedType(typeof(FireCommand), "fire")]
[JsonDerivedType(typeof(HitCommand), "hit")]
[JsonDerivedType(typeof(SwingCommand), "swing")]
[JsonDerivedType(typeof(ReloadCommand), "reload")]
[JsonDerivedType(typeof(WeaponCommand), "weapon")]
[JsonDerivedType(typeof(HoldCommand), "hold")]
[JsonDerivedType(typeof(UseCommand), "use")]
[JsonDerivedType(typeof(MoveItemCommand), "move")]
[JsonDerivedType(typeof(SplitCommand), "split")]
[JsonDerivedType(typeof(LoadMagazineCommand), "load")]
[JsonDerivedType(typeof(UnloadMagazineCommand), "unload")]
[JsonDerivedType(typeof(LogCommand), "log")]
[JsonDerivedType(typeof(PlaceCommand), "place")]
[JsonDerivedType(typeof(UpgradeCommand), "upgrade")]
[JsonDerivedType(typeof(DemolishCommand), "demolish")]
[JsonDerivedType(typeof(RecipeCommand), "recipe")]
[JsonDerivedType(typeof(AssignCommand), "assign")]
[JsonDerivedType(typeof(AlarmCommand), "alarm")]
[JsonDerivedType(typeof(OpenCommand), "open")]
public abstract record PlayerCommand;
