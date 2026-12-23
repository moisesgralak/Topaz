using Aetherion.Core.Models;
using Aetherion.Data.Loaders;
using Aetherion.World.Catalogs;
using Aetherion.World.Services;
using Xunit;

namespace Aetherion.World.Tests;

/// <summary>
/// Real STAGE/WAYPOINT integration. SafetyArea integration requires the
/// existing SafetyAreaLoaderAdapter result contract and is tested separately.
/// No source JSON is modified.
/// </summary>
public sealed class WorldMapCatalogV2RealDataIntegrationTests
{
    [Fact]
    public void RealStagesAndWaypointsAreIndexedWithoutInventingStageLinks()
    {
        var root = FindTopazRoot();
        var dataDir = Path.Combine(root, "mir4-server-jsons");
        var stages = new StageDataLoader().Load(Path.Combine(dataDir, "STAGE.json"));
        Assert.True(stages.IsValid, "STAGE.json did not pass validation.");
        Assert.Equal(662, stages.TotalRecords);
        Assert.Equal(662, stages.DistinctStageIdCount);

        var validIds = stages.Records.Where(x => x.StageId.HasValue)
            .Select(x => x.StageId!.Value).ToHashSet();
        var waypoints = new WaypointLoader().Load(Path.Combine(dataDir, "WAYPOINT.json"), validIds);
        Assert.True(waypoints.IsValid, string.Join(Environment.NewLine,
            waypoints.Diagnostics.Select(x => $"{x.Code}: {x.Message}")));

        // Do not fabricate SafetyArea associations. The full real-data SafetyArea
        // loader can be connected once its result shape and directory are confirmed.
        var links = new StageLinkService(stages, Array.Empty<SafetyAreaRecord>());
        var catalog = new WorldMapCatalog(stages, links, waypoints);

        Assert.Equal(662, catalog.GetResult().StageCount);
        Assert.Equal(8, catalog.GetResult().TotalWaypoints);
        Assert.Equal(6, catalog.GetResult().LinkedWaypointCount);
        Assert.Equal(2, catalog.GetResult().UnassignedWaypointCount);
        Assert.Equal(5, catalog.GetWaypointsByStageId(100002010).Count);
        Assert.Single(catalog.GetWaypointsByStageId(100002012));
        Assert.All(catalog.GetUnassignedWaypoints(), x => Assert.Null(x.StageId));
        Assert.DoesNotContain(waypoints.Diagnostics, x => x.IsError);
        Assert.NotNull(catalog.GetWaypointById(100001));
    }

    private static string FindTopazRoot()
    {
        for (DirectoryInfo? current = new DirectoryInfo(AppContext.BaseDirectory);
             current is not null; current = current.Parent)
        {
            if (File.Exists(Path.Combine(current.FullName, "mir4-server-jsons", "STAGE.json")) &&
                File.Exists(Path.Combine(current.FullName, "mir4-server-jsons", "WAYPOINT.json")))
                return current.FullName;
        }
        throw new DirectoryNotFoundException(
            "Could not locate Topaz/mir4-server-jsons with STAGE.json and WAYPOINT.json.");
    }
}
