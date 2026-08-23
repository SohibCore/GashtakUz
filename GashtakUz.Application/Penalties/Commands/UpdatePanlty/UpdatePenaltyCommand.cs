using MediatR;
using GashtakUz.Application.Penalties.Dtos;

namespace GashtakUz.Application.Penalties.Commands.UpdatePanlty
{
    public record UpdatePenaltyCommand(UpdatePenaltyDlDto dto) : IRequest<PenaltyDto>;
}
