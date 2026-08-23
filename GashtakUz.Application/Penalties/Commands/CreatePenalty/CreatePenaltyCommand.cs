using MediatR;
using GashtakUz.Application.Penalties.Dtos;

namespace GashtakUz.Application.Penalties.Commands.CreatePenalty
{
    public record CreatePenaltyCommand(CreatePenaltyDlDto dto) : IRequest<PenaltyDto>;
}
