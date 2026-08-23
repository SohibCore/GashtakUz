using GashtakUz.Domain.Enums;

namespace GashtakUz.Application.Meetings.Dtos
{
    public class MeetingListDto
    {
        public long Id { get; set; }
        public long GroupId { get; set; }
        public string? Title { get; set; }
        public DateTime ScheduledDate { get; set; }
        public MeetingStatus MeetingStatus { get; set; }
    }
}
