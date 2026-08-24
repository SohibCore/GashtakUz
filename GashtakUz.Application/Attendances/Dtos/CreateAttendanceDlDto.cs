using GashtakUz.Domain.Enums;

namespace GashtakUz.Application.Attendances.Dtos
{
    public class CreateAttendanceDlDto
    {
        public long MeetingId { get; set; }
        public long GroupMemberId { get; set; }
        public AttendanceStatus AttendanceStatus { get; set; }
        public DateTime? ArrivalTime { get; set; }
        public string? Note { get; set; }
    }
}
