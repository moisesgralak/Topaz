using Aetherion.Core.Models;
namespace Aetherion.Core.Interfaces;
public interface ISafetyAreaManager
{
    IReadOnlyList<SafetyAreaRecord> GetByFileName(string fileName);
}
