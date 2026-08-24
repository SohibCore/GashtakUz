using MediatR;
using GashtakUz.Application.GroupMembers.Dtos;

namespace GashtakUz.Application.GroupMembers.Commands.CreateGroupMember
{
    public record CreateGroupMemberCommand(CreateGroupMemberDlDto dto) : IRequest<GroupMemberDto>;
}
