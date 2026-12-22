namespace Aetherion.Core.Diagnostics;
public sealed record SafetyAreaDiagnostic(string File, int Index, string Severity, string Code, string Message);
