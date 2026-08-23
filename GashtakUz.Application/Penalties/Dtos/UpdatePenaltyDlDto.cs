using GashtakUz.Domain.Enums;

namespace GashtakUz.Application.Penalties.Dtos
{
    public class UpdatePenaltyDlDto
    {
        public long Id { get; set; }
        public long? AttendanceId { get; set; }
        public decimal? Amount { get; set; }
        public PenaltyReason? Reason { get; set; }
        public bool? IsPaid { get; set; }
        public DateTime? PaidDate { get; set; }
    }
}
