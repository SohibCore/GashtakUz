using GashtakUz.Application.Attendances.Dtos;
using GashtakUz.Infrastructure.DataBase;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GashtakUz.Application.Attendances.Commands.UpdateAttendance
{
    public class UpdateAttendanceHandler : IRequestHandler<UpdateAttendanceCommand, AttendanceDto>
    {
        private readonly AppDbContext _context;
        public UpdateAttendanceHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<AttendanceDto> Handle(UpdateAttendanceCommand request, CancellationToken cancellation)
        {
            var attendance = await _context.Attendances.SingleOrDefaultAsync(x => x.Id == request.dto.Id && x.Status != Domain.Enums.Status.DELETED && x.IsActive == true, cancellation);

            if (attendance == null)
                throw new Exception("Attendance not found");

            if(request.dto.MeetingId.HasValue)
                attendance.MeetingId = request.dto.MeetingId.Value;

            if(request.dto.)
        }
    }
}
