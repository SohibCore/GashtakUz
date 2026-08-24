using MediatR;
using GashtakUz.Application.Groups.Dtos;

namespace GashtakUz.Application.Groups.Commands.CreateGroup
{
    public record CreateGroupCommand(CreateGroupDlDto dto) : IRequest<GroupDto>;
}
