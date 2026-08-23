using MediatR;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.PenaltyRules.Dtos;

namespace GashtakUz.Application.PenaltyRules.Queries.GetById
{
    public class GetByIdHandler : IRequestHandler<GetByIdQuery, PenaltyRuleDto>
    {
        private readonly AppDbContext _context;
        public GetByIdHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<PenaltyRuleDto> Handle(GetByIdQuery request, CancellationToken cancellation)
        {
            var rule = await _context.PenaltyRules
                .AsNoTracking()
                .Where(x => x.Id == request.Id && x.Status != Domain.Enums.Status.DELETED && x.IsActive == true)
                .Select(x => new PenaltyRuleDto
                {
                    Id = x.Id,
                    GroupId = x.GroupId,
                    AbsenceFine = x.AbsenceFine,
                    LateFine = x.LateFine,
                    GracePeriodMinutes = x.GracePeriodMinutes,
                }).FirstOrDefaultAsync(cancellation);

            if (rule == null)
                throw new Exception($"Rule not found : {request.Id}");
            return rule;
        }
    }
}
