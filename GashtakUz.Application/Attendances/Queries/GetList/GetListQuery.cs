using MediatR;
using GashtakUz.Application.Attendances.Dtos;

namespace GashtakUz.Application.Attendances.Queries.GetList
{
    public record GetListQuery(AttendanceFilterDto filter) : IRequest<List<AttendanceListDto>>;
}
