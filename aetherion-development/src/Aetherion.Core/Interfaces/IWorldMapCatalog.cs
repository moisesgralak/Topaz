using Aetherion.Core.Models;

namespace Aetherion.Core.Interfaces;

/// <summary>Read-only access to validated STAGE records and linked SafetyAreas.</summary>
public interface IWorldMapCatalog
{
    bool StageExists(int stageId);
    WorldMapRecord? GetByStageId(int stageId);
    IReadOnlyList<WorldMapRecord> GetAll();
    WorldMapCatalogResult GetResult();
}
