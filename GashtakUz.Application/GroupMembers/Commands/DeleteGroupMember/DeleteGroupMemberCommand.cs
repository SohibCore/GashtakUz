using MediatR;

namespace GashtakUz.Application.GroupMembers.Commands.DeleteGroupMember
{
    public record DeleteGroupMemberCommand(long Id) : IRequest<bool>;
}
