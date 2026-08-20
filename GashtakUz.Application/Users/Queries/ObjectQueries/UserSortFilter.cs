using GashtakUz.Application.Users.Dtos;

namespace GashtakUz.Application.Users.Queries.ObjectQueires
{
    public static class UserSortFilter
    {
        public static IQueryable<UserListDto> SortFilter(this IQueryable<UserListDto> query, UserFilterDto filter)
        {
            if (filter.Id.HasValue)
                query = query.Where(x => x.Id == filter.Id.Value);

            if (!string.IsNullOrWhiteSpace(filter.FullName))
                query = query.Where(x => x.FullName.ToLower() == filter.FullName.ToLower());

            if (!string.IsNullOrWhiteSpace(filter.UserName))
                query = query.Where(x => x.UserName.ToLower() == filter.UserName.ToLower());

            return query;
        }
    }
}
