using Aetherion.Core.Models;
using Aetherion.Core.Enums;
using Aetherion.World.Services;
using Xunit;

namespace Aetherion.World.Tests;

public sealed class StageLinkServiceTests
{
    private static StageDataLoadResult Stages(params int[] ids) =>
        new(true, ids.Select((id, i) => new StageDataRecord(id, "STAGE.json", i, $"{{\"StageID\":{id}}}"))
            .ToArray(), Array.Empty<Aetherion.Core.Diagnostics.StageDataDiagnostic>());

    [Fact]
    public void LinksOnlyExplicitIdsAndKeepsAllRecords()
    {
        var rows = new[]
        {
            new SafetyAreaRecord("a.json", 0, "ModelA", "{\"StageID\":1}"),
            new SafetyAreaRecord("b.json", 0, "ModelA", "{\"StageID\":999}"),
            new SafetyAreaRecord("c.json", 0, "ModelA", "{\"SafetyArea\":1}"),
            new SafetyAreaRecord("d.json", 0, "ModelB", "{\"Rows\":[]}"),
            new SafetyAreaRecord("e.json", 0, "ModelC", "{\"StageID\":\"bad\"}")
        };
        var service = new StageLinkService(Stages(1, 2), rows);
        Assert.True(service.StageExists(1));
        Assert.False(service.StageExists(999));
        Assert.Single(service.GetByStageId(1));
        Assert.Empty(service.GetByStageId(2));
        Assert.Equal(5, service.Result.Records.Count);
        Assert.Equal(1, service.GetStatistics().Matched);
        Assert.Equal(1, service.GetStatistics().Unmatched);
        Assert.Equal(1, service.GetStatistics().Missing);
        Assert.Equal(1, service.GetStatistics().NotApplicable);
        Assert.Equal(1, service.GetStatistics().Invalid);
        Assert.Equal(4, service.GetUnmatchedRecords().Count);
        Assert.Equal(3, service.GetDiagnostics().Count);
    }

    [Fact]
    public void RejectsDuplicateStageIds()
    {
        Assert.Throws<ArgumentException>(() => new StageLinkService(Stages(1, 1), Array.Empty<SafetyAreaRecord>()));
    }

    [Fact]
    public void SnapshotDoesNotFollowChangesToInputCollection()
    {
        var input = new List<SafetyAreaRecord> { new("a.json", 0, "ModelA", "{\"StageID\":1}") };
        var service = new StageLinkService(Stages(1), input);
        input.Clear();
        Assert.Single(service.GetByStageId(1));
        Assert.Equal(1, service.GetStatistics().SafetyAreaRecords);
    }
}
