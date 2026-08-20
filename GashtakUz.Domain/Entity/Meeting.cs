using GashtakUz.Domain.Enums;
using GashtakUz.Domain.Common;
using System.ComponentModel.DataAnnotations;
namespace GashtakUz.Domain.Entity
{
    public class Meeting : BaseEntity
    {
        public long Id { get; set; }
        public long GroupId { get; set; }
        public string? Title { get; set; }
        public DateTime ScheduledDate { get; set; }
        public Status Status { get; set; }
        public MeetingStatus MeetingStatus { get; set; }

        public Group Group { get; set; } = null!;
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
}
