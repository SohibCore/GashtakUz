using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GashtakUz.Domain.Entity
{
    [Table("SYS_PENALTY")]
    public class Penalty
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        [Column("ID")]
        public long Id { get; set; }

        [Column("ATTENDANCE_ID")]
        public long AttendanceId { get; set; }

        [Column("AMOUNT")]
        public decimal Amount { get; set; }

        [Column("REASON")]
        public int ReasonId { get; set; }

        [Column("IS_PAID")]
        public bool IsPaid { get; set; }

        [Column("PAID_DATE")]
        public DateTime? PaidDate { get; set; }

        public Attendance Attendance { get; set; } = null!;
    }
}
