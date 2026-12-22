using Aetherion.Core.Models;

namespace Aetherion.Core.Interfaces;

/// <summary>Reads STAGE data without changing the source file.</summary>
public interface IStageDataLoader
{
    /// <summary>Load and validate STAGE records from the supplied file path.</summary>
    StageDataLoadResult Load(string stageJsonPath);
}
