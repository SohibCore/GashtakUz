using MediatR;
using GashtakUz.Application.Meetings.Dtos;

namespace GashtakUz.Application.Meetings.Queries.GetList
{
    public record GetListQuery(MeetingFilterDto filter) : IRequest<List<MeetingListDto>>;
}
