namespace Aetherion.Core.Models;

/// <summary>A source STAGE object, retaining its original JSON without mutation.</summary>
public sealed record StageDataRecord(
    int? StageId,
    string SourceFile,
    int RecordIndex,
    string RawJson);
