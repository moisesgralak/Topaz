using Aetherion.Core.Models;
using Aetherion.Data.Repositories;
using Xunit;

namespace Aetherion.Data.Tests;

public sealed class SafetyAreaRepositoryTests
{
    private static SafetyAreaRecord Record(string file, int index, string format) =>
        new(file, index, format, "{}");

    [Fact]
    public void FindsRecordsByFileNameCaseInsensitively()
    {
        var repository = new SafetyAreaRepository(new[] { Record("SAFE_AREA_1.json", 0, "ModelA") });
        Assert.Single(repository.GetByFileName("safe_area_1.JSON"));
    }

    [Fact]
    public void FiltersByFormatAndPreservesDuplicates()
    {
        var repository = new SafetyAreaRepository(new[] {
            Record("a.json", 1, "ModelC"), Record("a.json", 0, "ModelC"), Record("b.json", 0, "ModelB")
        });
        Assert.Equal(new[] { 0, 1 }, repository.GetByFileName("a.json").Select(r => r.Index));
        Assert.Equal(2, repository.GetByFormat("modelc").Count);
    }

    [Fact]
    public void UnknownKeyReturnsEmpty()
    {
        var repository = new SafetyAreaRepository(Array.Empty<SafetyAreaRecord>());
        Assert.Empty(repository.GetByFileName("missing.json"));
        Assert.Empty(repository.GetByFormat("ModelA"));
    }

    [Fact]
    public void DoesNotTrackChangesToInputCollection()
    {
        var input = new List<SafetyAreaRecord> { Record("a.json", 0, "ModelA") };
        var repository = new SafetyAreaRepository(input);
        input.Clear();
        Assert.Single(repository.GetByFileName("a.json"));
    }

    [Fact]
    public void ReturnedCollectionsCannotBeModified()
    {
        var repository = new SafetyAreaRepository(new[] { Record("a.json", 0, "ModelA") });
        var list = Assert.IsAssignableFrom<IList<SafetyAreaRecord>>(repository.GetByFileName("a.json"));
        Assert.Throws<NotSupportedException>(() => list.Add(Record("b.json", 0, "ModelB")));
    }

    [Fact]
    public void RejectsInvalidRecords()
    {
        Assert.Throws<ArgumentException>(() => new SafetyAreaRepository(new[] { Record("", 0, "ModelA") }));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SafetyAreaRepository(new[] { Record("a.json", -1, "ModelA") }));
    }
}
