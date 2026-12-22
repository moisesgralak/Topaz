using Aetherion.Data.Loaders;
using Newtonsoft.Json.Linq;
using Xunit;
namespace Aetherion.Data.Tests;

public sealed class SafetyAreaLoaderAdapterTests
{
    [Fact]
    public void PreservesRowsCoordinatesAndEmptyFiles()
    {
        var dir = Path.Combine(Path.GetTempPath(), "aetherion-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            File.WriteAllText(Path.Combine(dir, "a.json"), "[{\"StageID\":1,\"SafetyArea\":0}]");
            File.WriteAllText(Path.Combine(dir, "b.json"), "[{\"Class\":\"X\",\"Rows\":[{\"Name\":7}]}]");
            File.WriteAllText(Path.Combine(dir, "c.json"), "[{\"Location\":{\"X\":-420,\"Y\":1760,\"Z\":860}}]");
            File.WriteAllText(Path.Combine(dir, "empty.json"), "[]");
            var result = new SafetyAreaLoaderAdapter().LoadDirectory(dir);
            Assert.True(result.IsValid);
            Assert.Equal(4, result.FilesDiscovered);
            Assert.Equal(3, result.RecordsLoaded);
            Assert.Single(result.EmptyFiles);
            Assert.Single(result.Repository.GetByFormat("ModelA"));
            var b = result.Repository.GetByFormat("ModelB").Single();
            Assert.Equal(7, JObject.Parse(b.RawJson)["Rows"]![0]!["Name"]!.Value<int>());
            Assert.Equal(-420, JObject.Parse(result.Repository.GetByFormat("ModelC").Single().RawJson)["Location"]!["X"]!.Value<int>());
        }
        finally { Directory.Delete(dir, true); }
    }

    [Fact]
    public void ReportsInvalidJsonWithoutDroppingOtherFiles()
    {
        var dir = Path.Combine(Path.GetTempPath(), "aetherion-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            File.WriteAllText(Path.Combine(dir, "bad.json"), "{");
            File.WriteAllText(Path.Combine(dir, "good.json"), "[{\"StageID\":1}]");
            var result = new SafetyAreaLoaderAdapter().LoadDirectory(dir);
            Assert.False(result.IsValid);
            Assert.Single(result.Diagnostics);
            Assert.Equal(1, result.RecordsLoaded);
        }
        finally { Directory.Delete(dir, true); }
    }
}
