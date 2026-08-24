using GashtakUz.Application.Attendances.Dtos;
using GashtakUz.Domain.Entity;
using GashtakUz.Infrastructure.DataBase;
using MediatR;

namespace GashtakUz.Application.Attendances.Commands.CreateAttendance
{
    public class CreateAttendanceHandler : IRequestHandler<CreateAttendanceCommand, AttendanceDto>
    {
        private readonly AppDbContext _context;
        public CreateAttendanceHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<AttendanceDto> Handle(CreateAttendanceCommand request, CancellationToken cancellation)
        {
            var attendance = new Attendance
            {
                MeetingId = request.dto.MeetingId,
                GroupMemberId = request.dto.GroupMemberId,
                AttendanceStatus = request.dto.AttendanceStatus,
                ArrivalTime = request.dto.ArrivalTime,
                Note = request.dto.Note,
            };

            await _context.Attendances.AddAsync(attendance, cancellation);
            await _context.SaveChangesAsync(cancellation);

            return new AttendanceDto
            {
                Id = attendance.Id,
                MeetingId = attendance.MeetingId,
                GroupMemberId = attendance.GroupMemberId,

            };
        }
    }
}
