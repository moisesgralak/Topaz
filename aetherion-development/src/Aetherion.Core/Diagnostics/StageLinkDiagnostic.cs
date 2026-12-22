namespace Aetherion.Core.Diagnostics;
public sealed record StageLinkDiagnostic(
    string Code,
    string Severity,
    string FileName,
    int RecordIndex,
    int? StageId,
    string Message);
