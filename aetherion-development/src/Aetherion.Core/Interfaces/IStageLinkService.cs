using Aetherion.Core.Diagnostics;
using Aetherion.Core.Models;
namespace Aetherion.Core.Interfaces;

/// <summary>Read-only lookups for explicit StageID references.</summary>
public interface IStageLinkService
{
    bool StageExists(int stageId);
    IReadOnlyList<StageLinkRecord> GetByStageId(int stageId);
    IReadOnlyList<StageLinkRecord> GetUnmatchedRecords();
    IReadOnlyList<StageLinkDiagnostic> GetDiagnostics();
    StageLinkStatistics GetStatistics();
}
