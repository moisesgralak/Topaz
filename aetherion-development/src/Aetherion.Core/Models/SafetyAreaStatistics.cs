namespace Aetherion.Core.Models;
public sealed record SafetyAreaStatistics(
    int TotalRecords,
    int FilesWithRecords,
    IReadOnlyDictionary<string, int> RecordsByFormat);
