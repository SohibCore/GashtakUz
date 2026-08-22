using MediatR;

namespace GashtakUz.Application.PenaltyRules.Commands.DeletePenaltyRule
{
    public record DeletePenaltyRuleCommand(int Id) : IRequest<bool>;
}
