using MediatR;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.Attendances.Dtos;
using GashtakUz.Application.Attendances.Queries.ObjectQueries;

namespace GashtakUz.Application.Attendances.Queries.GetList
{
    public class GetListHandler : IRequestHandler<GetListQuery, List<AttendanceListDto>>
    {
        private readonly AppDbContext _context;
        public GetListHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<AttendanceListDto>> Handle(GetListQuery request, CancellationToken cancellation)
        {
            var attendance = await _context.Attendances
                .AsNoTracking()
                .Where(x => x.Status != Domain.Enums.Status.DELETED && x.IsActive == true)
                .Select(x => new AttendanceListDto
                {
                    Id = x.Id,
                    GroupMemberId = x.GroupMemberId,
                    MeetingId = x.MeetingId,
                    AttendanceStatus = x.AttendanceStatus,
                    ArrivalTime = x.ArrivalTime,
                    Note = x.Note,
                }).SortFilter(request.filter)
                .ToListAsync(cancellation);

            return attendance;
        }
    }
}
