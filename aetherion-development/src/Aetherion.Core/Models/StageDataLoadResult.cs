using Aetherion.Core.Diagnostics;

namespace Aetherion.Core.Models;

/// <summary>Snapshot returned by the STAGE loader. Lists must not be mutated by consumers.</summary>
public sealed record StageDataLoadResult(
    bool IsValid,
    IReadOnlyList<StageDataRecord> Records,
    IReadOnlyList<StageDataDiagnostic> Diagnostics)
{
    public int TotalRecords => Records.Count;
    public int ValidStageIdCount => Records.Count(r => r.StageId.HasValue);
    public int DistinctStageIdCount => Records.Where(r => r.StageId.HasValue)
        .Select(r => r.StageId!.Value).Distinct().Count();
}
