using MediatR;
using GashtakUz.Application.Groups.Dtos;

namespace GashtakUz.Application.Groups.Commands.UpdateGroup
{
    public record UpdateGroupCommand(UpdateGroupDlDto dto) : IRequest<GroupDto>;
}
