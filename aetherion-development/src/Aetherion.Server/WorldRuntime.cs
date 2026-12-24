using Aetherion.Core.Models;
using Aetherion.Data.Loaders;
using Aetherion.World.Catalogs;
using Aetherion.World.Services;

namespace Aetherion.Server;

/// <summary>Read-only snapshot of the game-world data loaded at startup.</summary>
internal sealed class WorldRuntime
{
    public StageDataLoadResult Stages { get; }
    public SafetyAreaAdapterResult SafetyAreas { get; }
    public WaypointLoadResult Waypoints { get; }
    public StageLinkService StageLinks { get; }
    public WorldMapCatalog Catalog { get; }

    private WorldRuntime(StageDataLoadResult stages, SafetyAreaAdapterResult safetyAreas,
        WaypointLoadResult waypoints, StageLinkService stageLinks, WorldMapCatalog catalog)
    {
        Stages = stages;
        SafetyAreas = safetyAreas;
        Waypoints = waypoints;
        StageLinks = stageLinks;
        Catalog = catalog;
    }

    public static WorldRuntime Load(string jsonRoot, Action<string> log)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(jsonRoot);
        ArgumentNullException.ThrowIfNull(log);
        if (!Directory.Exists(jsonRoot)) throw new DirectoryNotFoundException(jsonRoot);

        string stagePath = Path.Combine(jsonRoot, "STAGE.json");
        string waypointPath = Path.Combine(jsonRoot, "WAYPOINT.json");
        string safetyPath = Path.Combine(jsonRoot, "SafetyArea");
        if (!File.Exists(stagePath)) throw new FileNotFoundException("STAGE.json missing", stagePath);
        if (!File.Exists(waypointPath)) throw new FileNotFoundException("WAYPOINT.json missing", waypointPath);
        if (!Directory.Exists(safetyPath)) throw new DirectoryNotFoundException(safetyPath);

        var stages = new StageDataLoader().Load(stagePath);
        log($"STAGE: {stages.TotalRecords} records, {stages.DistinctStageIdCount} distinct IDs, {stages.Diagnostics.Count} diagnostics");
        if (!stages.IsValid) throw new InvalidDataException("STAGE validation failed. Review loader diagnostics.");

        var safety = new SafetyAreaLoaderAdapter().LoadDirectory(safetyPath);
        log($"SafetyArea: {safety.FilesDiscovered} files, {safety.EmptyFiles.Count} empty arrays, {safety.RecordsLoaded} records, {safety.Diagnostics.Count} diagnostics");
        if (!safety.IsValid) throw new InvalidDataException("SafetyArea validation failed. Review loader diagnostics.");

        var validIds = stages.Records.Where(r => r.StageId.HasValue)
            .Select(r => r.StageId!.Value).ToHashSet();
        var waypoints = new WaypointLoader().Load(waypointPath, validIds);
        log($"WAYPOINT: {waypoints.TotalRecords} records, {waypoints.StageLinkedCount} stage-linked, {waypoints.CoordinateBasedCount} coordinate-based, {waypoints.Diagnostics.Count} diagnostics");
        if (!waypoints.IsValid) throw new InvalidDataException("WAYPOINT validation failed. Review loader diagnostics.");

        var links = new StageLinkService(stages, safety.Repository.GetAll());
        log($"StageLink: {links.GetDiagnostics().Count} diagnostics, {links.GetUnmatchedRecords().Count} unmatched");
        var catalog = new WorldMapCatalog(stages, links, waypoints);
        log($"WorldMapCatalog: {catalog.GetAll().Count} world records, {catalog.GetUnassignedWaypoints().Count} unassigned waypoints");
        return new WorldRuntime(stages, safety, waypoints, links, catalog);
    }
}
