using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GashtakUz.Domain.Entity
{
    public class PenaltyRule
    {
        public long Id { get; set; }

        [Column("GROUP_ID")]
        public long GroupId { get; set; }

        [Column("ABSENCE_FINE")]
        public decimal AbsenceFine { get; set; }

        [Column("LATE_FINE")]
        public decimal LateFine { get; set; }

        [Column("GRACE_PERIOD_MINUTES")]
        public int GracePeriodMinutes { get; set; }

        public Group Group { get; set; } = null!;
    }
}
