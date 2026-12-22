namespace Aetherion.Core.Models;
public sealed record StageLinkStatistics(
    int StageCount,
    int SafetyAreaRecords,
    int Matched,
    int Unmatched,
    int Missing,
    int Invalid,
    int NotApplicable);
