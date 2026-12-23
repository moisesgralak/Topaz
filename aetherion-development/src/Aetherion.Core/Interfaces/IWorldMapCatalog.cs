using Aetherion.Core.Models;
namespace Aetherion.Core.Interfaces;
public interface IWorldMapCatalog
{
    bool StageExists(int stageId);
    WorldMapRecord? GetByStageId(int stageId);
    IReadOnlyList<WorldMapRecord> GetAll();
    WorldMapCatalogResult GetResult();
    IReadOnlyList<WaypointRecord> GetWaypointsByStageId(int stageId);
    WaypointRecord? GetWaypointById(int waypointId);
    IReadOnlyList<WaypointRecord> GetUnassignedWaypoints();
}
