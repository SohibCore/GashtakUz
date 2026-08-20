using MediatR;
using GashtakUz.Application.Users.Dtos;

namespace GashtakUz.Application.Users.Queries.GetList
{
    public record GetListQuery(UserFilterDto filter) : IRequest<List<UserListDto>>;
}
