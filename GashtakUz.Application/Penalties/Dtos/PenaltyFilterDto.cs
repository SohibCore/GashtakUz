using GashtakUz.Domain.Enums;

namespace GashtakUz.Application.Penalties.Dtos
{
    public class PenaltyFilterDto
    {
        public long? Id { get; set; }
        public decimal? Amount { get; set; }
        public PenaltyReason? Reason { get; set; }
    }
}
