using MediatR;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.Attendances.Dtos;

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

            if (request.dto.MeetingId.HasValue)
                attendance.MeetingId = request.dto.MeetingId.Value;

            if (request.dto.ArrivalTime.HasValue)
                attendance.ArrivalTime = request.dto.ArrivalTime.Value;

            if (request.dto.GroupMemberId.HasValue)
                attendance.GroupMemberId = request.dto.GroupMemberId.Value;

            if (request.dto.AttendanceStatus.HasValue)
                attendance.AttendanceStatus = request.dto.AttendanceStatus.Value;

            if (!string.IsNullOrWhiteSpace(request.dto.Note))
                attendance.Note = request.dto.Note;

            attendance.ModifiedAt = DateTime.UtcNow;
            attendance.ModifiedUserId = null;

            await _context.SaveChangesAsync(cancellation);

            return new AttendanceDto
            {
                Id = request.dto.Id,
                MeetingId = attendance.MeetingId,
                ArrivalTime = attendance.ArrivalTime,
                GroupMemberId = attendance.GroupMemberId,
                AttendanceStatus = attendance.AttendanceStatus,
                Note = attendance.Note,
            };
        }
    }
}
