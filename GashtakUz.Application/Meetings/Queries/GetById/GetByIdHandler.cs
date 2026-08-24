using MediatR;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.Meetings.Dtos;

namespace GashtakUz.Application.Meetings.Queries.GetById
{
    public class GetByIdHandler : IRequestHandler<GetByIdQuery, MeetingDto>
    {
        private readonly AppDbContext _context;
        public GetByIdHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<MeetingDto> Handle(GetByIdQuery request, CancellationToken cancellation)
        {
            var meeting = await _context.Meetings
                .AsNoTracking()
                .Where(x => x.Id == request.Id && x.Status != Domain.Enums.Status.DELETED && x.IsActive == true)
                .Select(x => new MeetingDto
                {
                    Id = request.Id,
                    GroupId = x.GroupId,
                    Title = x.Title,
                    ScheduledDate = x.ScheduledDate,
                    MeetingStatus = x.MeetingStatus,
                }).FirstOrDefaultAsync(cancellation);

            if (meeting is null)
                throw new Exception("Meeting not found");

            return meeting;
        }
    }
}
