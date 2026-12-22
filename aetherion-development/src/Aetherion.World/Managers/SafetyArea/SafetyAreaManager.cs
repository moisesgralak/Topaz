using System.Collections.ObjectModel;
using Aetherion.Core.Interfaces;
using Aetherion.Core.Models;
namespace Aetherion.World.Managers.SafetyArea;

/// <summary>Read-only facade over a repository snapshot.</summary>
public sealed class SafetyAreaManager : ISafetyAreaManager
{
    private readonly ISafetyAreaRepository _repository;
    private readonly SafetyAreaStatistics _statistics;

    public SafetyAreaManager(ISafetyAreaRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        var records = repository.GetAll();
        var formats = records.GroupBy(r => r.Format, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);
        _statistics = new SafetyAreaStatistics(
            records.Count,
            records.Select(r => r.FileName).Distinct(StringComparer.OrdinalIgnoreCase).Count(),
            new ReadOnlyDictionary<string, int>(formats));
    }

    public IReadOnlyList<SafetyAreaRecord> GetByFileName(string fileName) => _repository.GetByFileName(fileName);
    public IReadOnlyList<SafetyAreaRecord> GetByFormat(string format) => _repository.GetByFormat(format);
    public SafetyAreaStatistics GetStatistics() => _statistics;
}
