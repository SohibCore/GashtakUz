using MediatR;
using GashtakUz.Application.Roles.Dtos;

namespace GashtakUz.Application.Roles.Queries.GetList
{
    public record GetListQuery(RoleFilterDto filter) : IRequest<List<RoleListDto>>;
}
