using System;
using System.Collections.Generic;
using KingdomZombies.Core.Items;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Items;

public sealed class ItemCatalogTests
{
    [Fact]
    public void Constructor_TwoTemplatesWithOneId_Throws()
    {
        ItemTemplate wood = TestItems.Catalog[TestItems.Wood];

        Should.Throw<ArgumentException>(() => new ItemCatalog([wood, wood]));
    }

    [Fact]
    public void Indexer_UnknownId_Throws()
    {
        Should.Throw<KeyNotFoundException>(() => TestItems.Catalog["no-such-item"]);
    }
}
