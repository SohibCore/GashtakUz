using MediatR;

namespace GashtakUz.Application.Groups.Commands.DeleteGroup
{
    public record DeleteGroupCommand(long Id) : IRequest<bool>;
}
