using MediatR;
using GashtakUz.Application.Attendances.Dtos;

namespace GashtakUz.Application.Attendances.Commands.CreateAttendance
{
    public record CreateAttendanceCommand(CreateAttendanceDlDto dto) : IRequest<AttendanceDto>;
}
