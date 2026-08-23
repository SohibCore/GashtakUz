using MediatR;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.Meetings.Dtos;
using GashtakUz.Application.Meetings.Queries.GetById;
using GashtakUz.Application.Meetings.Queries.ObjectQuery;

namespace GashtakUz.Application.Meetings.Queries.GetList
{
    public class GetListHandler : IRequestHandler<GetListQuery, List<MeetingListDto>>
    {
        private readonly AppDbContext _context;
        public GetListHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<MeetingListDto>> Handle(GetListQuery request, CancellationToken cancellation)
        {
            var meetings = await _context.Meetings
                .AsNoTracking()
                .Where(x => x.Status != Domain.Enums.Status.DELETED && x.IsActive == true)
                .Select(x => new MeetingListDto
                {
                    Id = x.Id,
                    GroupId = x.GroupId,
                    Title = x.Title,
                    ScheduledDate = x.ScheduledDate,
                    MeetingStatus = x.MeetingStatus,
                }).SortFilter(request.filter)
                .ToListAsync(cancellation);

            return meetings;
        }
    }
}
