using GashtakUz.Infrastructure.DataBase;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GashtakUz.Application.GroupMembers.Commands.DeleteGroupMember
{
    public class DeleteGroupMemberHandler : IRequestHandler<DeleteGroupMemberCommand, bool>
    {
        private readonly AppDbContext _context;
        public DeleteGroupMemberHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Handle(DeleteGroupMemberCommand request, CancellationToken cancellation)
        {
            var groupMember = await _context.GroupMembers.SingleOrDefaultAsync(x => x.Id == request.Id && x.Status != Domain.Enums.Status.DELETED && x.IsActive == true, cancellation);

            if (groupMember == null)
                throw new Exception("Group Member not found");

            groupMember.Status = Domain.Enums.Status.DELETED;
            groupMember.IsActive = false;
            await _context.SaveChangesAsync(cancellation);
            return true;
        }
    }
}
