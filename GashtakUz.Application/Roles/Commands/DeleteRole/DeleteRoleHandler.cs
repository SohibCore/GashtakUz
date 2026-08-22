using MediatR;
using GashtakUz.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;

namespace GashtakUz.Application.Roles.Commands.DeleteRole
{
    public class DeleteRoleHandler : IRequestHandler<DeleteRoleCommand, bool>
    {
        private readonly AppDbContext _context;
        public DeleteRoleHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Handle(DeleteRoleCommand request, CancellationToken cancellation)
        {
            var role = await _context.Roles.SingleOrDefaultAsync(x => x.Id == request.Id && x.Status != Status.DELETED && x.IsActive == true, cancellation);

            if (role == null)
                throw new Exception($"User not found : {request.Id}");

            role.Status = Status.DELETED;
            role.IsActive = false;

            await _context.SaveChangesAsync(cancellation);
            return true;
        }
    }
}
