using MediatR;
using GashtakUz.Application.GroupMembers.Dtos;

namespace GashtakUz.Application.GroupMembers.Queries.GetById
{
    public record GetByIdQuery(long Id) : IRequest<GroupMemberDto>;
}
