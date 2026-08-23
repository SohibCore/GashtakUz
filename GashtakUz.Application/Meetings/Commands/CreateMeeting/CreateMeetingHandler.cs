using MediatR;
using GashtakUz.Domain.Entity;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.Meetings.Dtos;

namespace GashtakUz.Application.Meetings.Commands.CreateMeeting
{
    public class CreateMeetingHandler : IRequestHandler<CreateMeetingCommand, MeetingDto>
    {
        private readonly AppDbContext _context;
        public CreateMeetingHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<MeetingDto> Handle(CreateMeetingCommand request, CancellationToken cancellation)
        {
            var meeting = new Meeting
            {
                GroupId = request.dto.GroupId,
                Title = request.dto.Title,
                ScheduledDate = request.dto.ScheduledDate,
                MeetingStatus = Domain.Enums.MeetingStatus.Planned,

                Status = Domain.Enums.Status.CREATED,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreateUserId = null
            };

            await _context.Meetings.AddAsync(meeting, cancellation);
            await _context.SaveChangesAsync(cancellation);

            return new MeetingDto
            {
                Id = meeting.Id,
                GroupId = meeting.GroupId,
                Title = meeting.Title,
                ScheduledDate = meeting.ScheduledDate,
                MeetingStatus = Domain.Enums.MeetingStatus.Planned,
            };
        }
    }
}
