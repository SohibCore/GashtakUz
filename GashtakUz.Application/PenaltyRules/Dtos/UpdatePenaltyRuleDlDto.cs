namespace GashtakUz.Application.PenaltyRules.Dtos
{
    public class UpdatePenaltyRuleDlDto
    {
        public long Id { get; set; }
        public decimal? AbsenceFine { get; set; }
        public decimal? LateFine { get; set; }
        public int? GracePeriodMinutes { get; set; }
    }
}
