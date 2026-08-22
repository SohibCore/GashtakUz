using GashtakUz.Application.Roles.Dtos;

namespace GashtakUz.Application.Roles.Queries.ObjectQueries
{
    public static class RoleSortFilter
    {
        public static IQueryable<RoleListDto> SortFilter(this IQueryable<RoleListDto> query, RoleFilterDto filter)
        {
            if (!string.IsNullOrWhiteSpace(filter.Name))
                query = query.Where(x => x.Name.ToLower() == filter.Name.ToLower());

            if (!string.IsNullOrWhiteSpace(filter.Description))
                query = query.Where(x => x.Description.ToLower() == filter.Description.ToLower());

            return query;
        }
    }
}
