using MediatR;

namespace GashtakUz.Application.Penalties.Commands.DeletePenalty
{
    public record DeletePenaltyCommand(int Id) : IRequest<bool>;
}
