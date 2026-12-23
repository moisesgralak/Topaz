namespace Aetherion.Core.Models;
public enum WaypointFormat { StageLinked, CoordinateBased }
public sealed record WaypointRecord(
    int Id, WaypointFormat Format, int? StageId, int RecordIndex, string RawJson);
