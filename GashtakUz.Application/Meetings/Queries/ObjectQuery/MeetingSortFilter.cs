using GashtakUz.Application.Meetings.Dtos;

namespace GashtakUz.Application.Meetings.Queries.ObjectQuery
{
    public static class MeetingSortFilter
    {
        public static IQueryable<MeetingListDto> SortFilter(this IQueryable<MeetingListDto> query, MeetingFilterDto filter)
        {

            if (filter.Id.HasValue)
                query = query.Where(x => x.Id == filter.Id.Value);

            if (filter.GroupId.HasValue)
                query = query.Where(x => x.GroupId == filter.GroupId.Value);

            return query;
        }
    }
}
