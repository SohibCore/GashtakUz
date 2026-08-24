using MediatR;
using GashtakUz.Application.GroupMembers.Dtos;

namespace GashtakUz.Application.GroupMembers.Queries.GetList
{
    public record GetListQuery(GroupMemberFilterDto filter) : IRequest<List<GroupMemberListDto>>;
}
