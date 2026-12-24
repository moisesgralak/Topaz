using Aetherion.Core.Models;
using Aetherion.Data.Loaders;
using Xunit;

namespace Aetherion.Data.Tests;

public sealed class WaypointRealDataIntegrationTests
{
    [Fact]
    public void RealWaypointsMatchStageCatalog()
    {
        var root = FindTopazRoot();
        var jsonDirectory = Path.Combine(root, "mir4-server-jsons");
        var stagePath = Path.Combine(jsonDirectory, "STAGE.json");
        var waypointPath = Path.Combine(jsonDirectory, "WAYPOINT.json");

        Assert.True(File.Exists(stagePath), $"Missing real data: {stagePath}");
        Assert.True(File.Exists(waypointPath), $"Missing real data: {waypointPath}");

        var stageData = new StageDataLoader().Load(stagePath);
        Assert.True(stageData.IsValid, "STAGE.json failed validation.");
        var validStageIds = stageData.Records
            .Where(record => record.StageId.HasValue)
            .Select(record => record.StageId!.Value)
            .ToHashSet();

        var result = new WaypointLoader().Load(waypointPath, validStageIds);
        Assert.True(result.IsValid, string.Join(Environment.NewLine,
            result.Diagnostics.Select(d => $"{d.Code} at index {d.RecordIndex}: {d.Message}")));
        Assert.Equal(8, result.TotalRecords);
        Assert.Equal(6, result.StageLinkedCount);
        Assert.Equal(2, result.CoordinateBasedCount);
        Assert.DoesNotContain(result.Diagnostics, d => d.IsError);

        var linked = result.Records.Where(r => r.Format == WaypointFormat.StageLinked).ToArray();
        Assert.All(linked, record =>
            Assert.True(record.StageId.HasValue && validStageIds.Contains(record.StageId.Value)));
        Assert.All(result.Records.Where(r => r.Format == WaypointFormat.CoordinateBased),
            record => Assert.Null(record.StageId));
        Assert.Equal(5, result.GetByStageId(100002010).Count);
        Assert.Single(result.GetByStageId(100002012));
    }

    private static string FindTopazRoot()
    {
        for (DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory);
             directory is not null;
             directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "mir4-server-jsons", "WAYPOINT.json")) &&
                File.Exists(Path.Combine(directory.FullName, "mir4-server-jsons", "STAGE.json")))
                return directory.FullName;
        }
        throw new DirectoryNotFoundException(
            "Topaz root containing mir4-server-jsons/WAYPOINT.json and STAGE.json was not found.");
    }
}
