using System.Collections.ObjectModel;
using Aetherion.Core.Interfaces;
using Aetherion.Core.Models;
namespace Aetherion.Data.Repositories;

public sealed class SafetyAreaRepository : ISafetyAreaRepository
{
    private readonly IReadOnlyList<SafetyAreaRecord> _all;
    private readonly IReadOnlyDictionary<string, IReadOnlyList<SafetyAreaRecord>> _byFile;
    private readonly IReadOnlyDictionary<string, IReadOnlyList<SafetyAreaRecord>> _byFormat;

    public SafetyAreaRepository(IEnumerable<SafetyAreaRecord> records)
    {
        ArgumentNullException.ThrowIfNull(records);
        var copy = records.Select(Validate).ToArray();
        _all = Array.AsReadOnly(copy);
        _byFile = Index(copy, r => r.FileName);
        _byFormat = Index(copy, r => r.Format);
    }

    public IReadOnlyList<SafetyAreaRecord> GetAll() => _all;
    public IReadOnlyList<SafetyAreaRecord> GetByFileName(string fileName) => Find(_byFile, fileName);
    public IReadOnlyList<SafetyAreaRecord> GetByFormat(string format) => Find(_byFormat, format);

    private static SafetyAreaRecord Validate(SafetyAreaRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        if (string.IsNullOrWhiteSpace(record.FileName)) throw new ArgumentException("FileName is required.");
        if (string.IsNullOrWhiteSpace(record.Format)) throw new ArgumentException("Format is required.");
        if (record.Index < 0) throw new ArgumentOutOfRangeException(nameof(record), "Index must be non-negative.");
        ArgumentNullException.ThrowIfNull(record.RawJson);
        return record with { };
    }

    private static IReadOnlyDictionary<string, IReadOnlyList<SafetyAreaRecord>> Index(
        IEnumerable<SafetyAreaRecord> records, Func<SafetyAreaRecord, string> key)
    {
        var groups = records.GroupBy(key, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key,
                g => (IReadOnlyList<SafetyAreaRecord>)Array.AsReadOnly(g.OrderBy(r => r.Index).ToArray()),
                StringComparer.OrdinalIgnoreCase);
        return new ReadOnlyDictionary<string, IReadOnlyList<SafetyAreaRecord>>(groups);
    }

    private static IReadOnlyList<SafetyAreaRecord> Find(
        IReadOnlyDictionary<string, IReadOnlyList<SafetyAreaRecord>> index, string? key)
        => !string.IsNullOrWhiteSpace(key) && index.TryGetValue(key, out var rows)
            ? rows : Array.Empty<SafetyAreaRecord>();
}
