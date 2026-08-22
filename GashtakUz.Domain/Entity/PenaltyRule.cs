using GashtakUz.Domain.Common;
using GashtakUz.Domain.Enums;

namespace GashtakUz.Domain.Entity
{
    public class PenaltyRule : BaseEntity
    {
        public long Id { get; set; }
        public long GroupId { get; set; }
        public decimal AbsenceFine { get; set; }
        public Status Status { get; set; }
        public decimal LateFine { get; set; }
        public int GracePeriodMinutes { get; set; }

        public Group Group { get; set; } = null!;
    }
}
