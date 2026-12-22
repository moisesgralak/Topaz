using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Aetherion.Core.Interfaces;
using Aetherion.Core.Models;

namespace Aetherion.Data.Repositories;

/// <summary>Read-only indexed snapshot of SafetyArea records.</summary>
public sealed class SafetyAreaRepository : ISafetyAreaRepository
{
    private readonly IReadOnlyDictionary<string, IReadOnlyList<SafetyAreaRecord>> _byFile;
    private readonly IReadOnlyDictionary<string, IReadOnlyList<SafetyAreaRecord>> _byFormat;

    public SafetyAreaRepository(IEnumerable<SafetyAreaRecord> records)
    {
        ArgumentNullException.ThrowIfNull(records);
        var snapshot = records.Select(CloneAndValidate).ToArray();
        _byFile = BuildIndex(snapshot, r => r.FileName, StringComparer.OrdinalIgnoreCase);
        _byFormat = BuildIndex(snapshot, r => r.Format, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyList<SafetyAreaRecord> GetByFileName(string fileName) =>
        Find(_byFile, fileName);

    public IReadOnlyList<SafetyAreaRecord> GetByFormat(string format) =>
        Find(_byFormat, format);

    private static SafetyAreaRecord CloneAndValidate(SafetyAreaRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        if (string.IsNullOrWhiteSpace(record.FileName))
            throw new ArgumentException("FileName cannot be empty.");
        if (string.IsNullOrWhiteSpace(record.Format))
            throw new ArgumentException("Format cannot be empty.");
        if (record.Index < 0)
            throw new ArgumentOutOfRangeException(nameof(record), "Index must be non-negative.");
        ArgumentNullException.ThrowIfNull(record.RawJson);
        return record with { };
    }

    private static IReadOnlyDictionary<string, IReadOnlyList<SafetyAreaRecord>> BuildIndex(
        IEnumerable<SafetyAreaRecord> source,
        Func<SafetyAreaRecord, string> selector,
        StringComparer comparer)
    {
        var dictionary = source.GroupBy(selector, comparer)
            .ToDictionary(g => g.Key,
                g => (IReadOnlyList<SafetyAreaRecord>)Array.AsReadOnly(g.OrderBy(r => r.Index).ToArray()),
                comparer);
        return new ReadOnlyDictionary<string, IReadOnlyList<SafetyAreaRecord>>(dictionary);
    }

    private static IReadOnlyList<SafetyAreaRecord> Find(
        IReadOnlyDictionary<string, IReadOnlyList<SafetyAreaRecord>> index, string key)
    {
        if (string.IsNullOrWhiteSpace(key)) return Array.Empty<SafetyAreaRecord>();
        return index.TryGetValue(key, out var matches) ? matches : Array.Empty<SafetyAreaRecord>();
    }
}
