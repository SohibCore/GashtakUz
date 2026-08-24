using GashtakUz.Application.GroupMembers.Dtos;

namespace GashtakUz.Application.GroupMembers.Queries.ObjectQueries
{
    public static class GroupMemnerSortFilter
    {
        public static IQueryable<GroupMemberListDto> SortFilter(this IQueryable<GroupMemberListDto> query, GroupMemberFilterDto filter)
        {
            if (!string.IsNullOrWhiteSpace(filter.UserName))
                query = query.Where(x => x.UserName.ToLower() == filter.UserName.ToLower());

            if (filter.RoleId.HasValue)
                query = query.Where(x => x.RoleId == filter.RoleId);

            return query;
        }
    }
}
