using Aetherion.Core.Diagnostics;
namespace Aetherion.Core.Models;
public sealed record WorldMapCatalogResult(
    IReadOnlyList<WorldMapRecord> Stages,
    IReadOnlyList<StageDataDiagnostic> StageDiagnostics,
    IReadOnlyList<StageLinkDiagnostic> LinkDiagnostics)
{
    public int StageCount => Stages.Count;
    public int LinkedSafetyAreaCount => Stages.Sum(stage => stage.SafetyAreaLinks.Count);
    public int TotalWaypoints { get; init; }
    public int LinkedWaypointCount { get; init; }
    public int UnassignedWaypointCount { get; init; }
    public IReadOnlyList<WaypointDiagnostic> WaypointDiagnostics { get; init; } = Array.Empty<WaypointDiagnostic>();
}
