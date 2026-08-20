using GashtakUz.Infrastructure.DataBase;
using MediatR;

namespace GashtakUz.Application.Users.Commands.DeleteUser
{
    /*public class DeleteUserHandler : IRequestHandler<DeleteUserCommand, long>
    {
        private readonly AppDbContext _context;
        public DeleteUserHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<long> Handle(DeleteUserCommand request, CancellationToken cancellation)
        {
            var user = _context.Users.SingleOrDefault(x => x.Id == request.Id);

            if (user == null)
                throw new Exception($"User not found : {request.Id}");
        }
    }*/
}
