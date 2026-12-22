using Aetherion.Data.Loaders;
using Aetherion.World.Managers.SafetyArea;
using Newtonsoft.Json.Linq;
using Xunit;
using Xunit.Abstractions;

namespace Aetherion.World.Tests;

public sealed class SafetyAreaRealDataIntegrationTests
{
    private readonly ITestOutputHelper _output;
    public SafetyAreaRealDataIntegrationTests(ITestOutputHelper output) => _output = output;

    private static string FindDirectory()
    {
        string? configured = Environment.GetEnvironmentVariable("AETHERION_SAFETYAREA_PATH");
        if (!string.IsNullOrWhiteSpace(configured))
        {
            if (!Directory.Exists(configured)) throw new DirectoryNotFoundException(configured);
            return configured;
        }
        for (DirectoryInfo? dir = new(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
        {
            string path = Path.Combine(dir.FullName, "mir4-server-jsons", "SafetyArea");
            if (Directory.Exists(path)) return path;
        }
        throw new DirectoryNotFoundException("SafetyArea not found; set AETHERION_SAFETYAREA_PATH.");
    }

    [Fact]
    [Trait("Category", "Integration")]
    public void LoadsRealFilesAndSeparatesFileFromRecordMetrics()
    {
        var result = new SafetyAreaLoaderAdapter().LoadDirectory(FindDirectory());
        foreach (string error in result.Diagnostics.Take(20)) _output.WriteLine(error);
        Assert.True(result.IsValid, $"Adapter diagnostics: {result.Diagnostics.Count}");

        var manager = new SafetyAreaManager(result.Repository);
        var records = result.Repository.GetAll();
        var fileGroups = records.GroupBy(r => r.FileName, StringComparer.OrdinalIgnoreCase).ToArray();
        var fileCounts = fileGroups.GroupBy(g => g.Select(r => r.Format).Distinct(StringComparer.OrdinalIgnoreCase).Count() == 1
                ? g.First().Format : "MixedFile", StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);
        var recordCounts = records.GroupBy(r => r.Format, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);
        int FileCount(string kind) => fileCounts.GetValueOrDefault(kind);
        int RecordCount(string kind) => recordCounts.GetValueOrDefault(kind);

        Assert.True(result.FilesDiscovered > 0);
        Assert.Equal(result.FilesDiscovered, result.EmptyFiles.Count + fileGroups.Length);
        Assert.Equal(records.Count, result.RecordsLoaded);
        Assert.Equal(records.Count, manager.GetStatistics().TotalRecords);
        Assert.Equal(records.Count, recordCounts.Values.Sum());
        Assert.Equal(fileGroups.Length, fileCounts.Values.Sum());
        Assert.Equal(0, FileCount("MixedFile"));
        Assert.Equal(0, RecordCount("Mixed"));
        Assert.Equal(0, RecordCount("Unknown"));

        foreach (var row in records)
        {
            Assert.Contains(manager.GetByFileName(row.FileName), x => x.Index == row.Index && x.RawJson == row.RawJson);
            Assert.Contains(manager.GetByFormat(row.Format), x => x.FileName == row.FileName && x.Index == row.Index);
            Assert.IsType<JObject>(JToken.Parse(row.RawJson));
        }

        _output.WriteLine($"TOTAL files={result.FilesDiscovered}; empty={result.EmptyFiles.Count}; records={records.Count}");
        foreach (var kind in new[] { "ModelA", "ModelB", "ModelC" })
            _output.WriteLine($"{kind}: files={FileCount(kind)}, records={RecordCount(kind)}");

        // Historical file-level baseline only; record-level B/C distribution is not fixed.
        if (result.FilesDiscovered == 435)
        {
            Assert.Equal(95, result.EmptyFiles.Count);
            Assert.Equal(353, records.Count);
            Assert.Equal(138, FileCount("ModelA"));
            Assert.Equal(196, FileCount("ModelB"));
            Assert.Equal(6, FileCount("ModelC"));
        }
    }
}
