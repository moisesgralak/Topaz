using Aetherion.Core.Diagnostics;

namespace Aetherion.Core.Models;

/// <summary>Snapshot of the catalog and existing validation diagnostics.</summary>
public sealed record WorldMapCatalogResult(
    IReadOnlyList<WorldMapRecord> Stages,
    IReadOnlyList<StageDataDiagnostic> StageDiagnostics,
    IReadOnlyList<StageLinkDiagnostic> LinkDiagnostics)
{
    public int StageCount => Stages.Count;
    public int LinkedSafetyAreaCount => Stages.Sum(stage => stage.SafetyAreaLinks.Count);
}
