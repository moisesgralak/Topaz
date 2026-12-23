using Aetherion.Core.Enums;
using Aetherion.Core.Interfaces;
using Aetherion.Core.Models;
namespace Aetherion.World.Catalogs;

/// <summary>Read-only catalog of validated stages, explicit safety links and waypoints.</summary>
public sealed class WorldMapCatalog : IWorldMapCatalog
{
    private readonly IReadOnlyDictionary<int, WorldMapRecord> _byId;
    private readonly IReadOnlyList<WorldMapRecord> _all;
    private readonly IReadOnlyDictionary<int, WaypointRecord> _waypointsById;
    private readonly IReadOnlyList<WaypointRecord> _unassigned;
    private readonly WorldMapCatalogResult _result;

    // Existing V1 constructor remains supported.
    public WorldMapCatalog(StageDataLoadResult stageData, IStageLinkService stageLinks)
        : this(stageData, stageLinks, null) { }

    public WorldMapCatalog(StageDataLoadResult stageData, IStageLinkService stageLinks,
        WaypointLoadResult? waypoints)
    {
        ArgumentNullException.ThrowIfNull(stageData);
        ArgumentNullException.ThrowIfNull(stageLinks);
        if (!stageData.IsValid || stageData.Records is null || stageData.Diagnostics is null)
            throw new ArgumentException("STAGE data is invalid or incomplete.", nameof(stageData));
        if (stageData.Records.Any(r => r is null || !r.StageId.HasValue))
            throw new ArgumentException("STAGE contains missing or invalid IDs.", nameof(stageData));
        var ids = stageData.Records.Select(r => r.StageId!.Value).ToArray();
        if (ids.Length != ids.Distinct().Count())
            throw new ArgumentException("STAGE contains duplicate IDs.", nameof(stageData));
        if (ids.Any(id => !stageLinks.StageExists(id)))
            throw new ArgumentException("StageLink index does not match STAGE data.", nameof(stageLinks));

        if (waypoints is not null && (!waypoints.IsValid || waypoints.Records is null || waypoints.Diagnostics is null))
            throw new ArgumentException("Waypoint load result is invalid or incomplete.", nameof(waypoints));
        var waypointRecords = waypoints?.Records ?? Array.Empty<WaypointRecord>();
        if (waypointRecords.Any(w => w is null || w.Id <= 0))
            throw new ArgumentException("Waypoints contain invalid IDs.", nameof(waypoints));
        if (waypointRecords.Select(w => w.Id).Distinct().Count() != waypointRecords.Count)
            throw new ArgumentException("Waypoints contain duplicate IDs.", nameof(waypoints));
        if (waypointRecords.Any(w => (w.Format == WaypointFormat.StageLinked &&
                    (!w.StageId.HasValue || !ids.Contains(w.StageId.Value))) ||
                    (w.Format == WaypointFormat.CoordinateBased && w.StageId.HasValue)))
            throw new ArgumentException("Waypoint references are inconsistent with STAGE.", nameof(waypoints));

        var stages = new List<WorldMapRecord>(stageData.Records.Count);
        foreach (var stage in stageData.Records)
        {
            var id = stage.StageId!.Value;
            var links = stageLinks.GetByStageId(id)
                ?? throw new ArgumentException("StageLink service returned null links.", nameof(stageLinks));
            if (links.Any(link => link is null || link.StageId != id || link.Status != StageLinkStatus.Matched))
                throw new ArgumentException("StageLink service returned inconsistent links.", nameof(stageLinks));
            stages.Add(new WorldMapRecord(stage, Array.AsReadOnly(links.ToArray()))
            {
                Waypoints = Array.AsReadOnly(waypointRecords.Where(w => w.StageId == id).ToArray())
            });
        }
        _all = stages.AsReadOnly();
        _byId = stages.ToDictionary(s => s.StageId);
        _waypointsById = waypointRecords.ToDictionary(w => w.Id);
        _unassigned = Array.AsReadOnly(waypointRecords.Where(w => !w.StageId.HasValue).ToArray());
        var linkDiagnostics = stageLinks.GetDiagnostics()
            ?? throw new ArgumentException("StageLink diagnostics are null.", nameof(stageLinks));
        _result = new WorldMapCatalogResult(_all,
            Array.AsReadOnly(stageData.Diagnostics.ToArray()),
            Array.AsReadOnly(linkDiagnostics.ToArray()))
        {
            TotalWaypoints = waypointRecords.Count,
            LinkedWaypointCount = waypointRecords.Count(w => w.StageId.HasValue),
            UnassignedWaypointCount = _unassigned.Count,
            WaypointDiagnostics = Array.AsReadOnly((waypoints?.Diagnostics ?? Array.Empty<WaypointDiagnostic>()).ToArray())
        };
    }

    public bool StageExists(int stageId) => _byId.ContainsKey(stageId);
    public WorldMapRecord? GetByStageId(int stageId) =>
        _byId.TryGetValue(stageId, out var record) ? record : null;
    public IReadOnlyList<WorldMapRecord> GetAll() => _all;
    public WorldMapCatalogResult GetResult() => _result;
    public IReadOnlyList<WaypointRecord> GetWaypointsByStageId(int stageId) =>
        GetByStageId(stageId)?.Waypoints ?? Array.Empty<WaypointRecord>();
    public WaypointRecord? GetWaypointById(int waypointId) =>
        _waypointsById.TryGetValue(waypointId, out var record) ? record : null;
    public IReadOnlyList<WaypointRecord> GetUnassignedWaypoints() => _unassigned;
}
