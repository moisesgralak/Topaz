using Aetherion.Core.Models;
using Aetherion.Data.Repositories;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Aetherion.Data.Loaders;

/// <summary>Read-only bridge from Topaz SafetyArea JSON files to Aetherion records.</summary>
public sealed class SafetyAreaLoaderAdapter
{
    public SafetyAreaAdapterResult LoadDirectory(string directory)
    {
        if (string.IsNullOrWhiteSpace(directory)) throw new ArgumentException("Directory required", nameof(directory));
        if (!Directory.Exists(directory)) throw new DirectoryNotFoundException(directory);
        var records = new List<SafetyAreaRecord>();
        var errors = new List<string>();
        var emptyFiles = new List<string>();
        var paths = Directory.GetFiles(directory, "*.json", SearchOption.TopDirectoryOnly);
        foreach (var path in paths.OrderBy(p => p, StringComparer.Ordinal))
        {
            var file = Path.GetFileName(path);
            try
            {
                var token = JToken.Parse(File.ReadAllText(path));
                if (token is not JArray array) { errors.Add($"{file}: root is not array"); continue; }
                if (array.Count == 0) emptyFiles.Add(file);
                for (var i = 0; i < array.Count; i++)
                {
                    if (array[i] is not JObject obj) { errors.Add($"{file}[{i}]: not object"); continue; }
                    var format = DetectFormat(obj);
                    if (format is "Mixed" or "Unknown") errors.Add($"{file}[{i}]: {format} format");
                    records.Add(new SafetyAreaRecord(file, i, format, obj.ToString(Formatting.None)));
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            { errors.Add($"{file}: {ex.GetType().Name}: {ex.Message}"); }
        }
        return new SafetyAreaAdapterResult(
            new SafetyAreaRepository(records),
            paths.Length,
            Array.AsReadOnly(emptyFiles.ToArray()),
            Array.AsReadOnly(errors.ToArray()));
    }

    public static string DetectFormat(JObject row)
    {
        var keys = row.Properties().Select(p => p.Name).ToHashSet(StringComparer.Ordinal);
        bool a = keys.Overlaps(new[] { "SafetyArea", "SafetyAreas", "StageID" });
        bool b = keys.Overlaps(new[] { "Class", "Properties", "Rows", "Type" });
        bool c = keys.Overlaps(new[] { "Location", "WarpCoordinate", "ActiveRadius", "UniqueID" });
        int count = (a ? 1 : 0) + (b ? 1 : 0) + (c ? 1 : 0);
        return count > 1 ? "Mixed" : a ? "ModelA" : b ? "ModelB" : c ? "ModelC" : "Unknown";
    }
}
