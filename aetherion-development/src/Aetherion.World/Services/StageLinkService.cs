using System.Text.Json;
using Aetherion.Core.Diagnostics;
using Aetherion.Core.Enums;
using Aetherion.Core.Interfaces;
using Aetherion.Core.Models;

namespace Aetherion.World.Services;

/// <summary>Immutable index of explicit SafetyArea StageID references.</summary>
public sealed class StageLinkService : IStageLinkService
{
    private readonly HashSet<int> _stages;
    private readonly IReadOnlyDictionary<int, IReadOnlyList<StageLinkRecord>> _byStage;
    private readonly IReadOnlyList<StageLinkRecord> _unmatched;
    private readonly IReadOnlyList<StageLinkDiagnostic> _diagnostics;
    private readonly StageLinkStatistics _statistics;
    public StageLinkResult Result { get; }

    public StageLinkService(StageDataLoadResult stageData, IEnumerable<SafetyAreaRecord> safetyRecords)
    {
        ArgumentNullException.ThrowIfNull(stageData);
        ArgumentNullException.ThrowIfNull(safetyRecords);
        if (!stageData.IsValid) throw new ArgumentException("STAGE data load is invalid.", nameof(stageData));
        if (stageData.Records is null || stageData.Diagnostics is null)
            throw new ArgumentException("STAGE data is incomplete.", nameof(stageData));
        if (stageData.Records.Any(r => !r.StageId.HasValue))
            throw new ArgumentException("STAGE contains missing or invalid IDs.", nameof(stageData));
        _stages = stageData.Records.Select(r => r.StageId!.Value).ToHashSet();
        if (_stages.Count != stageData.Records.Count)
            throw new ArgumentException("STAGE contains duplicate IDs.", nameof(stageData));

        var links = new List<StageLinkRecord>();
        var diagnostics = new List<StageLinkDiagnostic>();
        var byStage = new Dictionary<int, List<StageLinkRecord>>();
        foreach (var record in safetyRecords)
        {
            if (record is null) throw new ArgumentException("SafetyArea record cannot be null.", nameof(safetyRecords));
            StageLinkStatus status;
            int? stageId = null;
            try
            {
                using var doc = JsonDocument.Parse(record.RawJson);
                if (doc.RootElement.ValueKind != JsonValueKind.Object)
                    status = StageLinkStatus.Invalid;
                else if (!doc.RootElement.TryGetProperty("StageID", out var id))
                    status = record.Format == "ModelA" ? StageLinkStatus.Missing : StageLinkStatus.NotApplicable;
                else if (id.ValueKind != JsonValueKind.Number || !id.TryGetInt32(out var parsed))
                    status = StageLinkStatus.Invalid;
                else
                {
                    stageId = parsed;
                    status = _stages.Contains(parsed) ? StageLinkStatus.Matched : StageLinkStatus.Unmatched;
                }
            }
            catch (JsonException) { status = StageLinkStatus.Invalid; }
            var link = new StageLinkRecord(record, stageId, status);
            links.Add(link);
            if (status == StageLinkStatus.Matched)
            {
                if (!byStage.TryGetValue(stageId!.Value, out var group))
                    byStage.Add(stageId.Value, group = new List<StageLinkRecord>());
                group.Add(link);
            }
            else if (status is StageLinkStatus.Unmatched or StageLinkStatus.Invalid or StageLinkStatus.Missing)
                diagnostics.Add(new StageLinkDiagnostic(status.ToString().ToUpperInvariant(), "Warning",
                    record.FileName, record.Index, stageId, $"SafetyArea StageID status: {status}."));
        }

        var snapshot = links.AsReadOnly();
        _byStage = byStage.ToDictionary(kv => kv.Key,
            kv => (IReadOnlyList<StageLinkRecord>)kv.Value.AsReadOnly());
        _unmatched = links.Where(x => x.Status != StageLinkStatus.Matched).ToList().AsReadOnly();
        _diagnostics = diagnostics.AsReadOnly();
        _statistics = new StageLinkStatistics(_stages.Count, snapshot.Count,
            snapshot.Count(x => x.Status == StageLinkStatus.Matched),
            snapshot.Count(x => x.Status == StageLinkStatus.Unmatched),
            snapshot.Count(x => x.Status == StageLinkStatus.Missing),
            snapshot.Count(x => x.Status == StageLinkStatus.Invalid),
            snapshot.Count(x => x.Status == StageLinkStatus.NotApplicable));
        Result = new StageLinkResult(true, snapshot, _diagnostics, _statistics);
    }

    public bool StageExists(int stageId) => _stages.Contains(stageId);
    public IReadOnlyList<StageLinkRecord> GetByStageId(int stageId) =>
        _byStage.TryGetValue(stageId, out var records) ? records : Array.Empty<StageLinkRecord>();
    public IReadOnlyList<StageLinkRecord> GetUnmatchedRecords() => _unmatched;
    public IReadOnlyList<StageLinkDiagnostic> GetDiagnostics() => _diagnostics;
    public StageLinkStatistics GetStatistics() => _statistics;
}
