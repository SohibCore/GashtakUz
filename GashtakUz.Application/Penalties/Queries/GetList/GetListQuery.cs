using MediatR;
using GashtakUz.Application.Penalties.Dtos;

namespace GashtakUz.Application.Penalties.Queries.GetList
{
    public record GetListQuery(PenaltyFilterDto filter) : IRequest<List<PenaltyListDto>>;
}
