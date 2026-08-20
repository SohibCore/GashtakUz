using GashtakUz.Domain.Common;
using GashtakUz.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace GashtakUz.Domain.Entity
{
    public class Attendance : BaseEntity
    {
        public long Id { get; set; }
        public long MeetingId { get; set; }
        public long GroupMemberId { get; set; }
        public AttendanceStatus AttendanceStatus { get; set; }
        public Status Status { get; set; }
        public DateTime? ArrivalTime { get; set; }
        public string? Note { get; set; }

        public Meeting Meeting { get; set; } = null!;
        public GroupMember GroupMember { get; set; } = null!;
    }
}
