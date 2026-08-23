using MediatR;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;

namespace GashtakUz.Application.Meetings.Commands.DeleteMeeting
{
    public class DeleteMeetingHandler : IRequestHandler<DeleteMeetingCommand, bool>
    {
        private readonly AppDbContext _context;
        public DeleteMeetingHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Handle(DeleteMeetingCommand request, CancellationToken cancellation)
        {
            var meeting = await _context.Meetings.SingleOrDefaultAsync(x => x.Id == request.Id && x.Status != Domain.Enums.Status.DELETED && x.IsActive == true, cancellation);

            if (meeting is null)
                throw new Exception("Meeting not found");

            meeting.Status = Domain.Enums.Status.DELETED;
            meeting.IsActive = false;
            await _context.SaveChangesAsync(cancellation);
            return true;
        }
    }
}
