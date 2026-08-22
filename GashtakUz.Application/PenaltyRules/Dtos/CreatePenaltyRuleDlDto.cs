namespace GashtakUz.Application.PenaltyRules.Dtos
{
    public class CreatePenaltyRuleDlDto
    {
        public long GroupId { get; set; }
        public decimal AbsenceFine { get; set; }
        public decimal LateFine { get; set; }
        public int GracePeriodMinutes { get; set; }
    }
}
