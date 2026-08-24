using MediatR;

namespace GashtakUz.Application.PenaltyRules.Commands.DeletePenaltyRule
{
    public record DeletePenaltyRuleCommand(long Id) : IRequest<bool>;
}
