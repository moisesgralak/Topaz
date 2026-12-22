using System.Text.Json;
using Aetherion.Data.Loaders;
using Xunit;

namespace Aetherion.Data.Tests;

public sealed class StageDataLoaderTests
{
    private static void WithJson(string json, Action<string> test)
    {
        var path = Path.Combine(Path.GetTempPath(), $"aetherion-stage-{Guid.NewGuid():N}.json");
        try
        {
            File.WriteAllText(path, json);
            test(path);
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }

    [Fact]
    public void LoadsAndPreservesRecords()
    {
        const string json = "[{\"StageID\":101,\"Name\":\"Map\"},{\"StageID\":102}]";
        WithJson(json, path =>
        {
            var result = new StageDataLoader().Load(path);
            Assert.True(result.IsValid);
            Assert.Equal(2, result.TotalRecords);
            Assert.Equal(2, result.DistinctStageIdCount);
            Assert.Equal(101, result.Records[0].StageId);
            using var doc = JsonDocument.Parse(result.Records[0].RawJson);
            Assert.Equal("Map", doc.RootElement.GetProperty("Name").GetString());
            Assert.Equal(json, File.ReadAllText(path));
        });
    }

    [Fact]
    public void ReportsMissingInvalidAndDuplicateIdsWithoutDroppingRecords()
    {
        WithJson("[{\"StageID\":7},{\"StageID\":7},{\"StageID\":\"8\"},{}]", path =>
        {
            var result = new StageDataLoader().Load(path);
            Assert.True(result.IsValid);
            Assert.Equal(4, result.TotalRecords);
            Assert.Equal(2, result.ValidStageIdCount);
            Assert.Equal(1, result.DistinctStageIdCount);
            Assert.Contains(result.Diagnostics, d => d.Code == "STAGE_ID_DUPLICATE");
            Assert.Contains(result.Diagnostics, d => d.Code == "STAGE_ID_INVALID");
            Assert.Contains(result.Diagnostics, d => d.Code == "STAGE_ID_MISSING");
        });
    }

    [Theory]
    [InlineData("{")]
    [InlineData("{\"StageID\":1}")]
    public void RejectsInvalidOrNonArrayRoot(string json)
    {
        WithJson(json, path => Assert.False(new StageDataLoader().Load(path).IsValid));
    }

    [Fact]
    public void ReportsMissingFile()
    {
        var result = new StageDataLoader().Load(Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json"));
        Assert.False(result.IsValid);
        Assert.Contains(result.Diagnostics, d => d.Code == "STAGE_FILE_NOT_FOUND");
    }
}
