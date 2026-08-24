using MediatR;

namespace GashtakUz.Application.Attendances.Commands.DeleteAttendance
{
    public record DeleteAttendanceCommand(long Id) : IRequest<bool>;
}
