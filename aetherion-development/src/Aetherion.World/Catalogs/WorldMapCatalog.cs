using Aetherion.Core.Interfaces;
using Aetherion.Core.Models;

namespace Aetherion.World.Catalogs;

/// <summary>Immutable, read-only index built from validated STAGE and StageLink data.</summary>
public sealed class WorldMapCatalog : IWorldMapCatalog
{
    private readonly IReadOnlyDictionary<int, WorldMapRecord> _byId;
    private readonly IReadOnlyList<WorldMapRecord> _all;
    private readonly WorldMapCatalogResult _result;

    public WorldMapCatalog(StageDataLoadResult stageData, IStageLinkService stageLinks)
    {
        ArgumentNullException.ThrowIfNull(stageData);
        ArgumentNullException.ThrowIfNull(stageLinks);
        if (!stageData.IsValid || stageData.Records is null || stageData.Diagnostics is null)
            throw new ArgumentException("STAGE data is invalid or incomplete.", nameof(stageData));
        if (stageData.Records.Any(record => record is null || !record.StageId.HasValue))
            throw new ArgumentException("STAGE contains missing or invalid IDs.", nameof(stageData));

        var ids = stageData.Records.Select(record => record.StageId!.Value).ToArray();
        if (ids.Length != ids.Distinct().Count())
            throw new ArgumentException("STAGE contains duplicate IDs.", nameof(stageData));
        if (ids.Any(id => !stageLinks.StageExists(id)))
            throw new ArgumentException("StageLink index does not match STAGE data.", nameof(stageLinks));

        var stages = new List<WorldMapRecord>(stageData.Records.Count);
        foreach (var record in stageData.Records)
        {
            var links = stageLinks.GetByStageId(record.StageId!.Value)
                ?? throw new ArgumentException("StageLink service returned null links.", nameof(stageLinks));
            if (links.Any(link => link is null || link.StageId != record.StageId ||
                                  link.Status != Aetherion.Core.Enums.StageLinkStatus.Matched))
                throw new ArgumentException("StageLink service returned inconsistent links.", nameof(stageLinks));
            stages.Add(new WorldMapRecord(record, Array.AsReadOnly(links.ToArray())));
        }

        _all = stages.AsReadOnly();
        _byId = stages.ToDictionary(stage => stage.StageId);
        var linkDiagnostics = stageLinks.GetDiagnostics()
            ?? throw new ArgumentException("StageLink diagnostics are null.", nameof(stageLinks));
        _result = new WorldMapCatalogResult(
            _all,
            Array.AsReadOnly(stageData.Diagnostics.ToArray()),
            Array.AsReadOnly(linkDiagnostics.ToArray()));
    }

    public bool StageExists(int stageId) => _byId.ContainsKey(stageId);
    public WorldMapRecord? GetByStageId(int stageId) =>
        _byId.TryGetValue(stageId, out var record) ? record : null;
    public IReadOnlyList<WorldMapRecord> GetAll() => _all;
    public WorldMapCatalogResult GetResult() => _result;
}
