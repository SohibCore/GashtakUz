using MediatR;
using GashtakUz.Application.Roles.Dtos;

namespace GashtakUz.Application.Roles.Queries.GetById
{
    public record GetByIdQuery(int Id) : IRequest<RoleDto>;
}
