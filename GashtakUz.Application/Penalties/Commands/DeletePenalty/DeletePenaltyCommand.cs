using MediatR;

namespace GashtakUz.Application.Penalties.Commands.DeletePenalty
{
    public record DeletePenaltyCommand(long Id) : IRequest<bool>;
}
