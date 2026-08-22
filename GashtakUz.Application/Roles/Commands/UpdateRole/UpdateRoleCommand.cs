using MediatR;
using GashtakUz.Application.Roles.Dtos;

namespace GashtakUz.Application.Roles.Commands.UpdateRole
{
    public record UpdateRoleCommand(UpdateRoleDlDto dto) : IRequest<RoleDto>;
}
