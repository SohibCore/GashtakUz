using MediatR;
using GashtakUz.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;

namespace GashtakUz.Application.Users.Commands.DeleteUser
{
    public class DeleteUserHandler : IRequestHandler<DeleteUserCommand, bool>
    {
        private readonly AppDbContext _context;
        public DeleteUserHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellation)
        {
            var user = await _context.Users.SingleOrDefaultAsync(x => x.Id == request.Id && x.Status != Status.DELETED && x.IsActive == true, cancellation);

            if (user == null)
                throw new Exception($"User not found : {request.Id}");

            user.Status = Status.DELETED;
            user.IsActive = false;
            await _context.SaveChangesAsync(cancellation);

            return true;
        }
    }
}
