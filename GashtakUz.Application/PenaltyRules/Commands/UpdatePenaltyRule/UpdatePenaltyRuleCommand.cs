using MediatR;
using GashtakUz.Application.PenaltyRules.Dtos;

namespace GashtakUz.Application.PenaltyRules.Commands.UpdatePenaltyRule
{
    public record UpdatePenaltyRuleCommand(UpdatePenaltyRuleDlDto dto) : IRequest<PenaltyRuleDto>;
}
