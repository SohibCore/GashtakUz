using GashtakUz.Domain.Common;
using GashtakUz.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GashtakUz.Domain.Entity
{
    [Table("SYS_ATTENDANCE")]
    public class Attendance : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        [Column("ID")]
        public long Id { get; set; }

        [Column("METTING_ID")]
        public long MeetingId { get; set; }

        [Column("GROUP_MEMBER_ID")]
        public long GroupMemberId { get; set; }

        [Column("STATUS")]
        public int StatusId { get; set; }

        [Column("ARRIVAL_TIME")]
        public DateTime? ArrivalTime { get; set; }

        [Column("NOTE")]
        public string? Note { get; set; }

        public Meeting Meeting { get; set; } = null!;
        public GroupMember GroupMember { get; set; } = null!;
        public MeetingStatus Status { get; set; }
    }
}
