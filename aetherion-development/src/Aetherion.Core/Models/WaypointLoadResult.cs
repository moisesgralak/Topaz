namespace Aetherion.Core.Models;
public sealed record WaypointLoadResult(
    bool IsValid,
    IReadOnlyList<WaypointRecord> Records,
    IReadOnlyList<WaypointDiagnostic> Diagnostics)
{
    public int TotalRecords => Records.Count;
    public int StageLinkedCount => Records.Count(x => x.Format == WaypointFormat.StageLinked);
    public int CoordinateBasedCount => Records.Count(x => x.Format == WaypointFormat.CoordinateBased);
    public IReadOnlyList<WaypointRecord> GetByStageId(int stageId) =>
        Array.AsReadOnly(Records.Where(x => x.StageId == stageId).ToArray());
    public WaypointRecord? GetById(int id) => Records.FirstOrDefault(x => x.Id == id);
}
