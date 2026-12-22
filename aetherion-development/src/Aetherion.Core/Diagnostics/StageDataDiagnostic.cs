using Aetherion.Core.Enums;

namespace Aetherion.Core.Diagnostics;

public sealed record StageDataDiagnostic(
    string Code,
    StageDataDiagnosticSeverity Severity,
    string SourceFile,
    int? RecordIndex,
    string Message);
