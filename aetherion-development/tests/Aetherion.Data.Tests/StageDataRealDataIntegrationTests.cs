using System.Security.Cryptography;
using System.Text.Json;
using Aetherion.Data.Loaders;
using Xunit;
using Xunit.Abstractions;

namespace Aetherion.Data.Tests;

public sealed class StageDataRealDataIntegrationTests
{
    private readonly ITestOutputHelper _output;
    public StageDataRealDataIntegrationTests(ITestOutputHelper output) => _output = output;

    private static string FindStageFile()
    {
        var configured = Environment.GetEnvironmentVariable("AETHERION_STAGE_PATH");
        if (!string.IsNullOrWhiteSpace(configured))
        {
            if (!File.Exists(configured)) throw new FileNotFoundException("Configured STAGE file not found", configured);
            return Path.GetFullPath(configured);
        }

        for (DirectoryInfo? dir = new(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
        {
            var root = Path.Combine(dir.FullName, "mir4-server-jsons");
            if (!Directory.Exists(root)) continue;
            var direct = Path.Combine(root, "STAGE.json");
            if (File.Exists(direct)) return direct;
            var matches = Directory.GetFiles(root, "STAGE.json", SearchOption.AllDirectories);
            if (matches.Length == 1) return matches[0];
            if (matches.Length > 1)
                throw new InvalidOperationException("Multiple STAGE.json files found; set AETHERION_STAGE_PATH explicitly.");
        }
        throw new FileNotFoundException("STAGE.json not found under mir4-server-jsons; set AETHERION_STAGE_PATH.");
    }

    [Fact]
    [Trait("Category", "Integration")]
    public void LoadsRealStageWithoutDataLoss()
    {
        var path = FindStageFile();
        var before = SHA256.HashData(File.ReadAllBytes(path));
        var result = new StageDataLoader().Load(path);
        var after = SHA256.HashData(File.ReadAllBytes(path));

        Assert.True(before.SequenceEqual(after), "STAGE.json changed during loading.");
        Assert.True(result.IsValid, string.Join("; ", result.Diagnostics.Select(d => d.Code + ": " + d.Message)));
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        Assert.Equal(JsonValueKind.Array, document.RootElement.ValueKind);
        Assert.Equal(document.RootElement.GetArrayLength(), result.TotalRecords);
        Assert.Equal(result.TotalRecords, result.Records.Count);
        Assert.Equal(result.Records.Count(r => r.StageId.HasValue), result.ValidStageIdCount);
        Assert.Equal(result.Records.Where(r => r.StageId.HasValue).Select(r => r.StageId).Distinct().Count(),
            result.DistinctStageIdCount);

        for (var i = 0; i < result.Records.Count; i++)
        {
            var record = result.Records[i];
            Assert.Equal(i, record.RecordIndex);
            Assert.Equal(path, record.SourceFile);
            using var original = JsonDocument.Parse(document.RootElement[i].GetRawText());
            using var loaded = JsonDocument.Parse(record.RawJson);
            Assert.Equal(original.RootElement.GetRawText(), loaded.RootElement.GetRawText());
        }

        _output.WriteLine($"STAGE path={path}");
        _output.WriteLine($"STAGE records={result.TotalRecords}; valid IDs={result.ValidStageIdCount}; distinct IDs={result.DistinctStageIdCount}; diagnostics={result.Diagnostics.Count}");
        foreach (var group in result.Diagnostics.GroupBy(d => d.Code).OrderBy(g => g.Key))
            _output.WriteLine($"Diagnostic {group.Key}={group.Count()}");

        // Historical audit baseline for this repository snapshot; investigate changes rather than altering the loader.
        Assert.Equal(662, result.TotalRecords);
    }
}
