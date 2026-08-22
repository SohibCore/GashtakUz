using GashtakUz.Domain.Enums;

namespace GashtakUz.Application.PenaltyRules.Dtos
{
    public class PenaltyRuleDto
    {
        public long Id { get; set; }
        public long GroupId { get; set; }
        public decimal AbsenceFine { get; set; }
        public decimal LateFine { get; set; }
        public int GracePeriodMinutes { get; set; }
    }
}
