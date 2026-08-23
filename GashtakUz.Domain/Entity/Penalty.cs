using GashtakUz.Domain.Common;
using GashtakUz.Domain.Enums;

namespace GashtakUz.Domain.Entity
{
    public class Penalty : BaseEntity
    {
        public long Id { get; set; }
        public long AttendanceId { get; set; }
        public decimal Amount { get; set; }
        public PenaltyReason Reason { get; set; }
        public Status Status { get; set; }
        public bool IsPaid { get; set; }
        public DateTime? PaidDate { get; set; }

        public Attendance Attendance { get; set; } = null!;
    }
}
