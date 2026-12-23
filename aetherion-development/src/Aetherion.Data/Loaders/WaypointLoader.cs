using System.Text.Json;
using Aetherion.Core.Interfaces;
using Aetherion.Core.Models;

namespace Aetherion.Data.Loaders;

/// <summary>Reads WAYPOINT.json without changing source data.</summary>
public sealed class WaypointLoader : IWaypointLoader
{
    public WaypointLoadResult Load(string waypointJsonPath, IReadOnlySet<int>? validStageIds = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(waypointJsonPath);
        var records = new List<WaypointRecord>();
        var diagnostics = new List<WaypointDiagnostic>();
        if (!File.Exists(waypointJsonPath))
        {
            diagnostics.Add(new("FILE_MISSING", "Waypoint file was not found.", -1, true));
            return Snapshot(false, records, diagnostics);
        }
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(waypointJsonPath));
            if (doc.RootElement.ValueKind != JsonValueKind.Array)
            {
                diagnostics.Add(new("ROOT_NOT_ARRAY", "Expected a JSON array.", -1, true));
                return Snapshot(false, records, diagnostics);
            }
            var seen = new HashSet<int>();
            int index = 0;
            foreach (var item in doc.RootElement.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object)
                {
                    diagnostics.Add(new("INVALID_RECORD", "Record must be an object.", index++, true));
                    continue;
                }
                bool stageModel = item.TryGetProperty("WayPointId", out _);
                bool coordinateModel = item.TryGetProperty("UniqueID", out _);
                if (stageModel == coordinateModel)
                {
                    diagnostics.Add(new("AMBIGUOUS_FORMAT", "Expected exactly one of WayPointId or UniqueID.", index++, true));
                    continue;
                }
                string idField = stageModel ? "WayPointId" : "UniqueID";
                if (!ReadInt(item, idField, out int id) || id <= 0)
                {
                    diagnostics.Add(new("INVALID_ID", "Waypoint ID must be a positive integer.", index++, true));
                    continue;
                }
                if (!seen.Add(id))
                {
                    diagnostics.Add(new("DUPLICATE_ID", $"Duplicate waypoint ID {id}.", index++, true));
                    continue;
                }
                int? stageId = null;
                if (stageModel)
                {
                    if (!ReadInt(item, "StageId", out int parsed) || parsed <= 0)
                    {
                        diagnostics.Add(new("INVALID_STAGE", "Stage-linked waypoint needs a positive StageId.", index++, true));
                        continue;
                    }
                    stageId = parsed;
                    if (validStageIds is not null && !validStageIds.Contains(parsed))
                        diagnostics.Add(new("UNKNOWN_STAGE", $"StageId {parsed} is not in the supplied catalog.", index, true));
                }
                else if (!ReadString(item, "Location") || !ReadString(item, "WarpCoordinate"))
                {
                    diagnostics.Add(new("INVALID_COORDINATES", "Coordinate waypoint requires Location and WarpCoordinate strings.", index++, true));
                    continue;
                }
                records.Add(new(id, stageModel ? WaypointFormat.StageLinked : WaypointFormat.CoordinateBased,
                    stageId, index, item.GetRawText()));
                index++;
            }
        }
        catch (JsonException ex)
        {
            diagnostics.Add(new("INVALID_JSON", ex.Message, -1, true));
        }
        catch (IOException ex)
        {
            diagnostics.Add(new("IO_ERROR", ex.Message, -1, true));
        }
        catch (UnauthorizedAccessException ex)
        {
            diagnostics.Add(new("ACCESS_DENIED", ex.Message, -1, true));
        }
        return Snapshot(!diagnostics.Any(x => x.IsError), records, diagnostics);
    }

    private static bool ReadInt(JsonElement obj, string name, out int value)
    {
        value = 0;
        return obj.TryGetProperty(name, out var field) &&
            field.ValueKind == JsonValueKind.Number && field.TryGetInt32(out value);
    }
    private static bool ReadString(JsonElement obj, string name) =>
        obj.TryGetProperty(name, out var field) && field.ValueKind == JsonValueKind.String &&
        !string.IsNullOrWhiteSpace(field.GetString());
    private static WaypointLoadResult Snapshot(bool valid, List<WaypointRecord> records, List<WaypointDiagnostic> diagnostics) =>
        new(valid, records.AsReadOnly(), diagnostics.AsReadOnly());
}
