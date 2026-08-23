using GashtakUz.Application.PenaltyRules.Dtos;
using GashtakUz.Application.PenaltyRules.Queries.ObjectQueries;
using GashtakUz.Infrastructure.DataBase;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GashtakUz.Application.PenaltyRules.Queries.GetList
{
    public class GetListHandler : IRequestHandler<GetListQuery, List<PenaltyRuleListDto>>
    {
        private readonly AppDbContext _context;
        public GetListHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<PenaltyRuleListDto>> Handle(GetListQuery request, CancellationToken cancellation)
        {
            var rule = await _context.PenaltyRules
                .AsNoTracking()
                .Where(x => x.Status != Domain.Enums.Status.DELETED && x.IsActive == true)
                .Select(x => new PenaltyRuleListDto
                {
                    Id = x.Id,
                    GroupId = x.GroupId,
                    AbsenceFine = x.AbsenceFine,
                    LateFine = x.LateFine,
                    GracePeriodMinutes = x.GracePeriodMinutes,
                }).SortFilter(request.filter)
                .ToListAsync(cancellation);

            return rule;
        }
    }
}
