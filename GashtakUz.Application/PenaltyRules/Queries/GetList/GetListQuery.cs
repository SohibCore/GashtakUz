using MediatR;
using GashtakUz.Application.PenaltyRules.Dtos;

namespace GashtakUz.Application.PenaltyRules.Queries.GetList
{
    public record GetListQuery(PenaltyRuleFilterDto filter) : IRequest<List<PenaltyRuleListDto>>;
}
