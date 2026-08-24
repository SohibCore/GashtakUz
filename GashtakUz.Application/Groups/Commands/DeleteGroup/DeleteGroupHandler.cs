using MediatR;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;

namespace GashtakUz.Application.Groups.Commands.DeleteGroup
{
    public class DeleteGroupHandler : IRequestHandler<DeleteGroupCommand, bool>
    {
        private readonly AppDbContext _context;
        public DeleteGroupHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Handle(DeleteGroupCommand request, CancellationToken cancellation)
        {
            var group = await _context.Groups.SingleOrDefaultAsync(x => x.Id == request.Id && x.Status != Domain.Enums.Status.DELETED && x.IsActive == true, cancellation);

            if (group == null)
                throw new Exception("Group not found");

            group.Status = Domain.Enums.Status.DELETED;
            group.IsActive = false;
            int save = await _context.SaveChangesAsync(cancellation);
            return save > 0;
        }
    }
}
