using MediatR;
using GashtakUz.Application.PenaltyRules.Dtos;

namespace GashtakUz.Application.PenaltyRules.Queries.GetById
{
    public record GetByIdQuery(int Id) : IRequest<PenaltyRuleDto>;
}
