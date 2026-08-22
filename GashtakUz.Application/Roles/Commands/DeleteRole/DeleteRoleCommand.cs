using MediatR;

namespace GashtakUz.Application.Roles.Commands.DeleteRole
{
    public record DeleteRoleCommand(int Id) : IRequest<bool>;
}
