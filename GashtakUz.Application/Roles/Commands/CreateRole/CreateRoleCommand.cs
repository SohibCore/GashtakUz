using MediatR;
using GashtakUz.Application.Roles.Dtos;

namespace GashtakUz.Application.Roles.Commands.CreateRole
{
    public record CreateRoleCommand(CreateRoleDlDto dto) : IRequest<RoleDto>;
}
