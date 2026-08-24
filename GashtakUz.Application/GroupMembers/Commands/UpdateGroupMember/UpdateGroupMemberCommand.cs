using MediatR;
using GashtakUz.Application.GroupMembers.Dtos;

namespace GashtakUz.Application.GroupMembers.Commands.UpdateGroupMember
{
    public record UpdateGroupMemberCommand(UpdateGroupMemberDlDto dto) : IRequest<GroupMemberDto>;
}
