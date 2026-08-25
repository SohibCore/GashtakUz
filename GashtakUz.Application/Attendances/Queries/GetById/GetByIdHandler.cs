using MediatR;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.Attendances.Dtos;

namespace GashtakUz.Application.Attendances.Queries.GetById
{
    public class GetByIdHandler : IRequestHandler<GetByIdQuery, AttendanceDto>
    {
        private readonly AppDbContext _context;
        public GetByIdHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<AttendanceDto> Handle(GetByIdQuery request, CancellationToken cancellation)
        {
            var attendance = await _context.Attendances
                .AsNoTracking()
                .Where(x => x.Id == request.Id && x.IsActive == true && x.Status != Domain.Enums.Status.DELETED)
                .Select(x => new AttendanceDto
                {
                    Id = x.Id,
                    GroupMemberId = x.GroupMemberId,
                    MeetingId = x.MeetingId,
                    AttendanceStatus = x.AttendanceStatus,
                    ArrivalTime = x.ArrivalTime,
                    Note = x.Note,

                }).FirstOrDefaultAsync(cancellation);

            if (attendance == null)
                throw new Exception("Attendance not found");

            return attendance;
        }
    }
}
