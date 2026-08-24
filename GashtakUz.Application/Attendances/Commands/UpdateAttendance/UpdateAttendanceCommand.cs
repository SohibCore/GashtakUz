using MediatR;
using GashtakUz.Application.Attendances.Dtos;

namespace GashtakUz.Application.Attendances.Commands.UpdateAttendance
{
    public record UpdateAttendanceCommand(UpdateAttendanceDlDto dto) : IRequest<AttendanceDto>;
}
