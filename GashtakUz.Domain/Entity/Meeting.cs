using GashtakUz.Domain.Enums;
using GashtakUz.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GashtakUz.Domain.Entity
{
    [Table("SYS_MEETING")]
    public class Meeting : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        [Column("ID")]
        public long Id { get; set; }

        [Column("GROUP_ID")]
        public long GroupId { get; set; }

        [Column("TITLE")]
        public string? Title { get; set; }

        [Column("SCHEDULED_DATE")]
        public DateTime ScheduledDate { get; set; }

        [Column("STATUS")]
        public int StatusId { get; set; }

        public Group Group { get; set; } = null!;
        public MeetingStatus Status { get; set; }
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
}
