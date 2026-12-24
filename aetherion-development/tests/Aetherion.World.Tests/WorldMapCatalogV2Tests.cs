using Aetherion.Core.Models;
using Aetherion.World.Catalogs;
using Aetherion.World.Services;
using Xunit;
namespace Aetherion.World.Tests;
public sealed class WorldMapCatalogV2Tests
{
    private static StageDataLoadResult Stages() => new(true,
        new[] { new StageDataRecord(100002010, "STAGE.json", 0, "{}"),
                new StageDataRecord(100002012, "STAGE.json", 1, "{}") },
        Array.Empty<Aetherion.Core.Diagnostics.StageDataDiagnostic>());

    [Fact]
    public void IndexesExplicitWaypointsAndLeavesCoordinateRecordsUnassigned()
    {
        var data = Stages();
        var links = new StageLinkService(data, Array.Empty<SafetyAreaRecord>());
        var waypoints = new WaypointLoadResult(true, new[] {
            new WaypointRecord(100001, WaypointFormat.StageLinked, 100002010, 0, "{}"),
            new WaypointRecord(100006, WaypointFormat.StageLinked, 100002012, 1, "{}"),
            new WaypointRecord(1021102, WaypointFormat.CoordinateBased, null, 2, "{}")
        }, Array.Empty<WaypointDiagnostic>());
        var catalog = new WorldMapCatalog(data, links, waypoints);
        Assert.Single(catalog.GetWaypointsByStageId(100002010));
        Assert.Single(catalog.GetWaypointsByStageId(100002012));
        Assert.Single(catalog.GetUnassignedWaypoints());
        Assert.Equal(1021102, catalog.GetWaypointById(1021102)!.Id);
        Assert.Null(catalog.GetWaypointById(-1));
        Assert.Equal(3, catalog.GetResult().TotalWaypoints);
        Assert.Equal(2, catalog.GetResult().LinkedWaypointCount);
        Assert.Equal(1, catalog.GetResult().UnassignedWaypointCount);
    }

    [Fact]
    public void V1ConstructorStillWorks()
    {
        var data = Stages();
        var catalog = new WorldMapCatalog(data, new StageLinkService(data, Array.Empty<SafetyAreaRecord>()));
        Assert.Equal(2, catalog.GetResult().StageCount);
        Assert.Empty(catalog.GetUnassignedWaypoints());
        Assert.Equal(0, catalog.GetResult().TotalWaypoints);
    }

    [Fact]
    public void RejectsUnknownWaypointStage()
    {
        var data = Stages();
        var waypoints = new WaypointLoadResult(true,
            new[] { new WaypointRecord(1, WaypointFormat.StageLinked, 999, 0, "{}") },
            Array.Empty<WaypointDiagnostic>());
        Assert.Throws<ArgumentException>(() => new WorldMapCatalog(data,
            new StageLinkService(data, Array.Empty<SafetyAreaRecord>()), waypoints));
    }
}
