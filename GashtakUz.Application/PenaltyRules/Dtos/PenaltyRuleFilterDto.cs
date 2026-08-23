namespace GashtakUz.Application.PenaltyRules.Dtos
{
    public class PenaltyRuleFilterDto
    {
        public long? Id { get; set; }
        public long? GroupId { get; set; }
        public int? GracePeriodMinutes { get; set; }
    }
}
