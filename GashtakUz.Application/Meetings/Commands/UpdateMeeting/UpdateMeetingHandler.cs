using MediatR;
using GashtakUz.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.Meetings.Dtos;

namespace GashtakUz.Application.Meetings.Commands.UpdateMeeting
{
    public class UpdateMeetingHandler : IRequestHandler<UpdateMeetingCommand, MeetingDto>
    {
        private readonly AppDbContext _context;
        public UpdateMeetingHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<MeetingDto> Handle(UpdateMeetingCommand request, CancellationToken cancellation)
        {
            var meeting = await _context.Meetings.SingleOrDefaultAsync(x => x.Id == request.dto.Id && x.Status != Domain.Enums.Status.DELETED && x.IsActive == true, cancellation);

            if (meeting is null)
                throw new Exception("Meeting not found");

            if (request.dto.GroupId.HasValue)
                meeting.GroupId = request.dto.GroupId.Value;

            if (!string.IsNullOrWhiteSpace(request.dto.Title))
                meeting.Title = request.dto.Title;

            if (request.dto.ScheduledDate.HasValue)
                meeting.ScheduledDate = request.dto.ScheduledDate.Value;

            if (request.dto.MeetingStatus.HasValue)
                meeting.MeetingStatus = request.dto.MeetingStatus.Value;

            if (meeting.ScheduledDate < DateTime.UtcNow && meeting.MeetingStatus == MeetingStatus.Planned)
                meeting.MeetingStatus = MeetingStatus.Completed;

            meeting.ModifiedUserId = null;
            meeting.ModifiedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellation);

            return new MeetingDto
            {
                Id = meeting.Id,
                GroupId = meeting.GroupId,
                Title = meeting.Title,
                ScheduledDate = meeting.ScheduledDate,
                MeetingStatus = meeting.MeetingStatus,
            };
        }
    }
}
