using MediatR;
using GashtakUz.Application.Groups.Dtos;

namespace GashtakUz.Application.Groups.Queries.GetList
{
    public record GetListQuery(GroupFilterDto filter) : IRequest<List<GroupListDto>>;
}
