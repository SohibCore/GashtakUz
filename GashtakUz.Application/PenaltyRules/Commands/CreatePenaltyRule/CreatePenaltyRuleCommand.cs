using GashtakUz.Application.PenaltyRules.Dtos;
using MediatR;

namespace GashtakUz.Application.PenaltyRules.Commands.CreatePenaltyRule
{
    public record CreatePenaltyRuleCommand(CreatePenaltyRuleDlDto dto) : IRequest<PenaltyRuleDto>;
}
