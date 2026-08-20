using MediatR;

namespace GashtakUz.Application.Users.Commands.DeleteUser
{
    public record DeleteUserCommand(long Id) : IRequest<bool>;
}
