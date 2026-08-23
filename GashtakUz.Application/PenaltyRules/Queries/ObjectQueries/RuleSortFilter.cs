using GashtakUz.Application.PenaltyRules.Dtos;

namespace GashtakUz.Application.PenaltyRules.Queries.ObjectQueries
{
    public static class RuleSortFilter
    {
        public static IQueryable<PenaltyRuleListDto> SortFilter(this IQueryable<PenaltyRuleListDto> query, PenaltyRuleFilterDto filter)
        {
            if (filter.Id.HasValue)
                query = query.Where(x => x.Id == filter.Id.Value);

            if (filter.GroupId.HasValue)
                query = query.Where(x => x.GroupId == filter.GroupId.Value);

            if (filter.GracePeriodMinutes.HasValue)
                query = query.Where(x => x.GracePeriodMinutes == filter.GracePeriodMinutes.Value);

            return query;
        }
    }
}
