using MediatR;
using GashtakUz.Application.Groups.Dtos;

namespace GashtakUz.Application.Groups.Queries.GetById
{
    public record GetByIdQuery(long Id) : IRequest<GroupDto>;
}
