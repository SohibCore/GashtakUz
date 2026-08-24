using MediatR;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;

namespace GashtakUz.Application.Attendances.Commands.DeleteAttendance
{
    public class DeleteAttendanceHandler : IRequestHandler<DeleteAttendanceCommand, bool>
    {
        private readonly AppDbContext _context;
        public DeleteAttendanceHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Handle(DeleteAttendanceCommand request, CancellationToken cancellation)
        {
            var attendance = await _context.Attendances.SingleOrDefaultAsync(x => x.Id == request.Id && x.Status != Domain.Enums.Status.DELETED && x.IsActive == true, cancellation);

            if (attendance == null)
                throw new Exception("Attendance not found");

            attendance.Status = Domain.Enums.Status.DELETED;
            attendance.IsActive = false;
            await _context.SaveChangesAsync(cancellation);
            return true;
        }
    }
}
