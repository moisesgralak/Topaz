namespace Aetherion.Core.Models;
public sealed record WorldMapRecord(
    StageDataRecord Stage,
    IReadOnlyList<StageLinkRecord> SafetyAreaLinks)
{
    public int StageId => Stage.StageId!.Value;
    public IReadOnlyList<SafetyAreaRecord> SafetyAreas =>
        Array.AsReadOnly(SafetyAreaLinks.Select(link => link.Source).ToArray());
    public IReadOnlyList<WaypointRecord> Waypoints { get; init; } = Array.Empty<WaypointRecord>();
}
