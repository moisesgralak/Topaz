using System.Text.Json;
using Aetherion.Core.Diagnostics;
using Aetherion.Core.Enums;
using Aetherion.Core.Interfaces;
using Aetherion.Core.Models;

namespace Aetherion.Data.Loaders;

/// <summary>Reads a root JSON array of STAGE objects without modifying the source.</summary>
public sealed class StageDataLoader : IStageDataLoader
{
    public StageDataLoadResult Load(string stageJsonPath)
    {
        var records = new List<StageDataRecord>();
        var diagnostics = new List<StageDataDiagnostic>();
        var source = stageJsonPath ?? string.Empty;

        StageDataLoadResult Fail(string code, string message)
        {
            diagnostics.Add(new StageDataDiagnostic(code, StageDataDiagnosticSeverity.Error,
                source, null, message));
            return new StageDataLoadResult(false, records.AsReadOnly(), diagnostics.AsReadOnly());
        }

        if (string.IsNullOrWhiteSpace(stageJsonPath))
            return Fail("STAGE_PATH_EMPTY", "A path to STAGE.json is required.");
        if (!File.Exists(stageJsonPath))
            return Fail("STAGE_FILE_NOT_FOUND", "The STAGE file does not exist.");

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(File.ReadAllText(stageJsonPath));
        }
        catch (JsonException ex)
        {
            return Fail("STAGE_JSON_INVALID", ex.Message);
        }
        catch (IOException ex)
        {
            return Fail("STAGE_IO_ERROR", ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Fail("STAGE_ACCESS_DENIED", ex.Message);
        }

        using (document)
        {
            if (document.RootElement.ValueKind != JsonValueKind.Array)
                return Fail("STAGE_ROOT_NOT_ARRAY", "Expected a JSON array at the root.");

            var firstSeen = new Dictionary<int, int>();
            var index = 0;
            foreach (var element in document.RootElement.EnumerateArray())
            {
                int? stageId = null;
                if (element.ValueKind != JsonValueKind.Object)
                {
                    diagnostics.Add(new StageDataDiagnostic("STAGE_RECORD_NOT_OBJECT",
                        StageDataDiagnosticSeverity.Warning, source, index,
                        "Record is not a JSON object; retained without StageID."));
                }
                else if (!element.TryGetProperty("StageID", out var idElement))
                {
                    diagnostics.Add(new StageDataDiagnostic("STAGE_ID_MISSING",
                        StageDataDiagnosticSeverity.Warning, source, index,
                        "StageID is missing."));
                }
                else if (idElement.ValueKind != JsonValueKind.Number || !idElement.TryGetInt32(out var parsed))
                {
                    diagnostics.Add(new StageDataDiagnostic("STAGE_ID_INVALID",
                        StageDataDiagnosticSeverity.Warning, source, index,
                        "StageID must be a JSON integer within Int32 range."));
                }
                else
                {
                    stageId = parsed;
                    if (firstSeen.TryGetValue(parsed, out var previous))
                        diagnostics.Add(new StageDataDiagnostic("STAGE_ID_DUPLICATE",
                            StageDataDiagnosticSeverity.Warning, source, index,
                            $"StageID {parsed} was previously seen at index {previous}."));
                    else
                        firstSeen.Add(parsed, index);
                }

                records.Add(new StageDataRecord(stageId, source, index, element.GetRawText()));
                index++;
            }
        }

        return new StageDataLoadResult(true, records.AsReadOnly(), diagnostics.AsReadOnly());
    }
}
