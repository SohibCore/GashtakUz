using GashtakUz.Application.Penalties.Dtos;

namespace GashtakUz.Application.Penalties.Queries.ObjectQueries
{
    public static class PenaltySortFilter
    {
        public static IQueryable<PenaltyListDto> SortFilter(this IQueryable<PenaltyListDto> query, PenaltyFilterDto filter)
        {
            if (filter.Id.HasValue)
                query = query.Where(x => x.Id == filter.Id.Value);
            if (filter.Reason.HasValue)
                query = query.Where(x => x.Reason == filter.Reason.Value);
            if (filter.Amount.HasValue)
                query = query.Where(x => x.Amount == filter.Amount.Value);

            return query;
        }
    }
}
