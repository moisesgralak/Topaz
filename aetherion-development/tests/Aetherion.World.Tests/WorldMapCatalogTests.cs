using Aetherion.Core.Models;
using Aetherion.World.Catalogs;
using Aetherion.World.Services;
using Xunit;

namespace Aetherion.World.Tests;

public sealed class WorldMapCatalogTests
{
    private static StageDataLoadResult Stages(params int?[] ids) =>
        new(true, ids.Select((id, index) =>
            new StageDataRecord(id, "STAGE.json", index, "{}"))
            .ToArray(), Array.Empty<Aetherion.Core.Diagnostics.StageDataDiagnostic>());

    [Fact]
    public void FindsStageAndExplicitlyMatchedSafetyArea()
    {
        var data = Stages(10, 20);
        var safety = new SafetyAreaRecord("area.json", 0, "ModelA", "{\"StageID\":10}");
        var links = new StageLinkService(data, new[] { safety });
        var catalog = new WorldMapCatalog(data, links);

        Assert.True(catalog.StageExists(10));
        Assert.False(catalog.StageExists(99));
        Assert.Null(catalog.GetByStageId(99));
        Assert.Single(catalog.GetByStageId(10)!.SafetyAreas);
        Assert.Empty(catalog.GetByStageId(20)!.SafetyAreas);
        Assert.Equal(2, catalog.GetResult().StageCount);
        Assert.Equal(1, catalog.GetResult().LinkedSafetyAreaCount);
    }

    [Fact]
    public void RejectsDuplicateStageIds()
    {
        var valid = Stages(10);
        var links = new StageLinkService(valid, Array.Empty<SafetyAreaRecord>());
        Assert.Throws<ArgumentException>(() => new WorldMapCatalog(Stages(10, 10), links));
    }

    [Fact]
    public void RejectsMissingStageId()
    {
        var links = new StageLinkService(Stages(10), Array.Empty<SafetyAreaRecord>());
        Assert.Throws<ArgumentException>(() => new WorldMapCatalog(Stages((int?)null), links));
    }

    [Fact]
    public void PreservesReadOnlySnapshot()
    {
        var data = Stages(10);
        var catalog = new WorldMapCatalog(data, new StageLinkService(data, Array.Empty<SafetyAreaRecord>()));
        var stages = Assert.IsAssignableFrom<IList<WorldMapRecord>>(catalog.GetAll());
        Assert.Throws<NotSupportedException>(() => stages.Add(catalog.GetByStageId(10)!));
    }
}
