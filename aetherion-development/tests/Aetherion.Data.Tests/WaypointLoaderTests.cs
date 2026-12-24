using Aetherion.Core.Models;
using Aetherion.Data.Loaders;
using Xunit;

namespace Aetherion.Data.Tests;
public sealed class WaypointLoaderTests
{
    private static WaypointLoadResult Load(string json, IReadOnlySet<int>? stages = null)
    {
        var path = Path.Combine(Path.GetTempPath(), $"aetherion-waypoint-{Guid.NewGuid():N}.json");
        try
        {
            File.WriteAllText(path, json);
            return new WaypointLoader().Load(path, stages);
        }
        finally { File.Delete(path); }
    }

    [Fact]
    public void ReadsBothModelsWithoutInventingStageId()
    {
        const string json = """
        [{"WayPointId":100001,"StageId":100002010,"WayPointName":930002},
         {"UniqueID":1021102,"Location":"(X=1,Y=2,Z=3)","WarpCoordinate":"(X=1,Y=2,Z=3)"}]
        """;
        var result = Load(json, new HashSet<int> { 100002010 });
        Assert.True(result.IsValid);
        Assert.Equal(2, result.TotalRecords);
        Assert.Equal(1, result.StageLinkedCount);
        Assert.Equal(1, result.CoordinateBasedCount);
        Assert.Null(result.GetById(1021102)!.StageId);
        Assert.Single(result.GetByStageId(100002010));
    }

    [Fact]
    public void ReportsUnknownStage()
    {
        var result = Load("""[{"WayPointId":1,"StageId":99}]""", new HashSet<int> { 1 });
        Assert.False(result.IsValid);
        Assert.Contains(result.Diagnostics, d => d.Code == "UNKNOWN_STAGE");
    }

    [Fact]
    public void RejectsDuplicateIds()
    {
        var result = Load("""[{"WayPointId":1,"StageId":10},{"WayPointId":1,"StageId":10}]""");
        Assert.False(result.IsValid);
        Assert.Contains(result.Diagnostics, d => d.Code == "DUPLICATE_ID");
    }

    [Fact]
    public void RejectsInvalidRoot()
    {
        var result = Load("{}");
        Assert.False(result.IsValid);
        Assert.Contains(result.Diagnostics, d => d.Code == "ROOT_NOT_ARRAY");
    }
}
