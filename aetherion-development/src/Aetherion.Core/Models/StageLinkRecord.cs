using Aetherion.Core.Enums;
namespace Aetherion.Core.Models;
public sealed record StageLinkRecord(SafetyAreaRecord Source, int? StageId, StageLinkStatus Status);
