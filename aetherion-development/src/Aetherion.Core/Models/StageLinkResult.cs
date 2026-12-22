using Aetherion.Core.Diagnostics;
namespace Aetherion.Core.Models;
public sealed record StageLinkResult(
    bool IsValid,
    IReadOnlyList<StageLinkRecord> Records,
    IReadOnlyList<StageLinkDiagnostic> Diagnostics,
    StageLinkStatistics Statistics);
