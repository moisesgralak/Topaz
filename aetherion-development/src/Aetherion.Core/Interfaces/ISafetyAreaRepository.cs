using Aetherion.Core.Models;
namespace Aetherion.Core.Interfaces;
public interface ISafetyAreaRepository
{
    IReadOnlyList<SafetyAreaRecord> GetAll();
    IReadOnlyList<SafetyAreaRecord> GetByFileName(string fileName);
    IReadOnlyList<SafetyAreaRecord> GetByFormat(string format);
}
