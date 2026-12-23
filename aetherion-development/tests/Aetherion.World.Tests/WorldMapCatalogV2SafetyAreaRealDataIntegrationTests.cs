using Aetherion.Core.Models;
using Aetherion.Data.Loaders;
using Aetherion.World.Catalogs;
using Aetherion.World.Services;
using Xunit;

namespace Aetherion.World.Tests;

/// <summary>
/// Read-only integration against the real Topaz STAGE, WAYPOINT and SafetyArea JSON files.
/// This test never modifies source data or invents StageID associations.
/// </summary>
public sealed class WorldMapCatalogV2SafetyAreaRealDataIntegrationTests
{
    [Fact]
    public void RealStageSafetyAreaAndWaypointDataBuildConsistentCatalog()
    {
        string root = FindTopazRoot();
        string jsonRoot = Path.Combine(root, "mir4-server-jsons");
        string safetyDirectory = Path.Combine(jsonRoot, "SafetyArea");
        Assert.True(Directory.Exists(safetyDirectory), $"Missing SafetyArea directory: {safetyDirectory}");

        var stages = new StageDataLoader().Load(Path.Combine(jsonRoot, "STAGE.json"));
        Assert.True(stages.IsValid, "STAGE.json failed validation.");
        Assert.Equal(662, stages.TotalRecords);
        Assert.Equal(662, stages.DistinctStageIdCount);

        var safety = new SafetyAreaLoaderAdapter().LoadDirectory(safetyDirectory);
        Assert.Equal(435, safety.FilesDiscovered);
        Assert.Equal(95, safety.EmptyFiles.Count);
        // An adapter diagnostic is reported, not suppressed: see the assertion message.
        Assert.True(safety.IsValid, string.Join(Environment.NewLine, safety.Diagnostics));
        var safetyRecords = safety.Repository.GetAll();
        Assert.Equal(safety.RecordsLoaded, safetyRecords.Count);

        var stageIds = stages.Records
            .Where(record => record.StageId.HasValue)
            .Select(record => record.StageId!.Value)
            .ToHashSet();
        var waypoints = new WaypointLoader().Load(Path.Combine(jsonRoot, "WAYPOINT.json"), stageIds);
        Assert.True(waypoints.IsValid, string.Join(Environment.NewLine,
            waypoints.Diagnostics.Select(d => $"{d.Code} at {d.RecordIndex}: {d.Message}")));
        Assert.Equal(8, waypoints.TotalRecords);
        Assert.Equal(6, waypoints.StageLinkedCount);
        Assert.Equal(2, waypoints.CoordinateBasedCount);

        var stageLinks = new StageLinkService(stages, safetyRecords);
        var catalog = new WorldMapCatalog(stages, stageLinks, waypoints);
        Assert.Equal(662, catalog.GetResult().StageCount);
        Assert.Equal(8, catalog.GetResult().TotalWaypoints);
        Assert.Equal(6, catalog.GetResult().LinkedWaypointCount);
        Assert.Equal(2, catalog.GetResult().UnassignedWaypointCount);
        Assert.Equal(5, catalog.GetWaypointsByStageId(100002010).Count);
        Assert.Single(catalog.GetWaypointsByStageId(100002012));
        Assert.All(catalog.GetUnassignedWaypoints(), record => Assert.Null(record.StageId));
        Assert.DoesNotContain(waypoints.Diagnostics, d => d.IsError);

        // Every catalog SafetyArea link must have been explicitly matched by StageLinkService.
        foreach (var stage in catalog.GetAll())
        {
            var expectedLinks = stageLinks.GetByStageId(stage.StageId);
            Assert.Equal(expectedLinks.Count, stage.SafetyAreaLinks.Count);
            Assert.All(stage.SafetyAreaLinks, link => Assert.Equal(stage.StageId, link.StageId));
        }
        Assert.Equal(stageLinks.GetByStageId(100002010).Count,
            catalog.GetByStageId(100002010)!.SafetyAreaLinks.Count);
    }

    private static string FindTopazRoot()
    {
        for (DirectoryInfo? current = new DirectoryInfo(AppContext.BaseDirectory);
             current is not null; current = current.Parent)
        {
            string jsonRoot = Path.Combine(current.FullName, "mir4-server-jsons");
            if (File.Exists(Path.Combine(jsonRoot, "STAGE.json")) &&
                File.Exists(Path.Combine(jsonRoot, "WAYPOINT.json")) &&
                Directory.Exists(Path.Combine(jsonRoot, "SafetyArea")))
                return current.FullName;
        }
        throw new DirectoryNotFoundException(
            "Topaz root containing STAGE.json, WAYPOINT.json and SafetyArea was not found.");
    }
}
