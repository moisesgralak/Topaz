using Aetherion.Data.Repositories;
namespace Aetherion.Data.Loaders;
public sealed record SafetyAreaAdapterResult(
    SafetyAreaRepository Repository,
    int FilesDiscovered,
    IReadOnlyList<string> EmptyFiles,
    IReadOnlyList<string> Diagnostics)
{
    public int RecordsLoaded => Repository.GetAll().Count;
    public bool IsValid => Diagnostics.Count == 0;
}
