using MediatR;
using GashtakUz.Application.Penalties.Dtos;

namespace GashtakUz.Application.Penalties.Queries.GetById
{
    public record GetByIdQuery(long Id) : IRequest<PenaltyDto>;
}
