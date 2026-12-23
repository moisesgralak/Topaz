using Aetherion.Core.Models;
namespace Aetherion.Core.Interfaces;
public interface IWaypointLoader
{
    WaypointLoadResult Load(string waypointJsonPath, IReadOnlySet<int>? validStageIds = null);
}
