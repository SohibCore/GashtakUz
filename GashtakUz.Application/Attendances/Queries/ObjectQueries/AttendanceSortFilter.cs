using GashtakUz.Application.Attendances.Dtos;

namespace GashtakUz.Application.Attendances.Queries.ObjectQueries
{
    public static class AttendanceSortFilter
    {
        public static IQueryable<AttendanceListDto> SortFilter(this IQueryable<AttendanceListDto> query, AttendanceFilterDto filter)
        {
            if (filter.Id.HasValue)
                query = query.Where(x => x.Id == filter.Id);

            return query;
        }
    }
}
