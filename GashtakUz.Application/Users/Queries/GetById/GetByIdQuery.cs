using MediatR;
using GashtakUz.Application.Users.Dtos;

namespace GashtakUz.Application.Users.Queries.GetById
{
    public record GetByIdQuery(long Id) : IRequest<UserDto>;
}
