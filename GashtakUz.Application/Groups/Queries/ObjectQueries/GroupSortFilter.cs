using GashtakUz.Application.Groups.Dtos;

namespace GashtakUz.Application.Groups.Queries.ObjectQueries
{
    public static class GroupSortFilter
    {
        public static IQueryable<GroupListDto> SortFilter(this IQueryable<GroupListDto> query, GroupFilterDto filter)
        {
            if (!string.IsNullOrWhiteSpace(filter.Name))
                query = query.Where(x => x.Name.ToLower() == filter.Name.ToLower());

            return query;
        }
    }
}
