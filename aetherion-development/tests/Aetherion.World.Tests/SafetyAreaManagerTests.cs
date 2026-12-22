using Aetherion.Core.Models;
using Aetherion.Data.Repositories;
using Aetherion.World.Managers.SafetyArea;
using Xunit;
namespace Aetherion.World.Tests;

public sealed class SafetyAreaManagerTests
{
    [Fact]
    public void QueriesAndStatisticsAreConsistent()
    {
        var rows = new[] {
            new SafetyAreaRecord("one.json", 0, "ModelA", "{}"),
            new SafetyAreaRecord("one.json", 1, "ModelA", "{}"),
            new SafetyAreaRecord("two.json", 0, "ModelC", "{}")
        };
        var manager = new SafetyAreaManager(new SafetyAreaRepository(rows));
        Assert.Equal(2, manager.GetByFileName("ONE.JSON").Count);
        Assert.Single(manager.GetByFormat("modelc"));
        Assert.Empty(manager.GetByFileName("missing.json"));
        var stats = manager.GetStatistics();
        Assert.Equal(3, stats.TotalRecords);
        Assert.Equal(2, stats.FilesWithRecords);
        Assert.Equal(2, stats.RecordsByFormat["ModelA"]);
        Assert.Equal(1, stats.RecordsByFormat["ModelC"]);
    }

    [Fact]
    public void EmptyRepositoryHasZeroStatistics()
    {
        var manager = new SafetyAreaManager(new SafetyAreaRepository(Array.Empty<SafetyAreaRecord>()));
        Assert.Equal(0, manager.GetStatistics().TotalRecords);
        Assert.Empty(manager.GetStatistics().RecordsByFormat);
    }
}
