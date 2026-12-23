namespace Aetherion.Core.Models;

/// <summary>A STAGE record and explicitly matched SafetyArea links.</summary>
public sealed record WorldMapRecord(
    StageDataRecord Stage,
    IReadOnlyList<StageLinkRecord> SafetyAreaLinks)
{
    public int StageId => Stage.StageId!.Value;
    public IReadOnlyList<SafetyAreaRecord> SafetyAreas =>
        Array.AsReadOnly(SafetyAreaLinks.Select(link => link.Source).ToArray());
}
