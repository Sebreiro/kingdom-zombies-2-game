using System.Text.Json.Serialization;

namespace KingdomZombies.Application.Messages;

/// <summary>Anything the host sends to a player.</summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "t")]
[JsonDerivedType(typeof(WorldMessage), "world")]
[JsonDerivedType(typeof(ChangesMessage), "changes")]
[JsonDerivedType(typeof(SnapshotMessage), "snapshot")]
[JsonDerivedType(typeof(SelfMessage), "self")]
public abstract record HostMessage;
