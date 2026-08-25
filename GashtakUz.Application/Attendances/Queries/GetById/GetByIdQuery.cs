using MediatR;
using GashtakUz.Application.Attendances.Dtos;

namespace GashtakUz.Application.Attendances.Queries.GetById
{
    public record GetByIdQuery(long Id) : IRequest<AttendanceDto>;
}
