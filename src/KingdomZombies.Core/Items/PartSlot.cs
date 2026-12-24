using System.Collections.Generic;

namespace KingdomZombies.Core.Items;

/// <summary>A place on a weapon or on a part where another part can be fitted.</summary>
public sealed record PartSlot
{
    public PartSlot(string id, string name, bool isRequired, params IReadOnlyList<string> accepts)
    {
        Id = id;
        Name = name;
        IsRequired = isRequired;
        Accepts = accepts;
    }

    public string Id { get; }

    public string Name { get; }

    /// <summary>A weapon does not fire while a required slot is empty.</summary>
    public bool IsRequired { get; }

    /// <summary>The fittings this slot takes. A part fits when it has one of them.</summary>
    public IReadOnlyList<string> Accepts { get; }
}
