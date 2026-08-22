using MediatR;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.PenaltyRules.Dtos;

namespace GashtakUz.Application.PenaltyRules.Commands.UpdatePenaltyRule
{
    public class UpdatePenaltyRuleHandler : IRequestHandler<UpdatePenaltyRuleCommand, PenaltyRuleDto>
    {
        private readonly AppDbContext _context;
        public UpdatePenaltyRuleHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<PenaltyRuleDto> Handle(UpdatePenaltyRuleCommand request, CancellationToken cancellation)
        {
            var rule = await _context.PenaltyRules.SingleOrDefaultAsync(x => x.Id == request.dto.Id && x.Status !=
            Domain.Enums.Status.DELETED && x.IsActive == true, cancellation);

            if (rule == null)
                throw new Exception($"Rule not found : {request.dto.Id}");

            if (request.dto.AbsenceFine.HasValue)
                rule.AbsenceFine = request.dto.AbsenceFine.Value;

            if (request.dto.LateFine.HasValue)
                rule.LateFine = request.dto.LateFine.Value;

            if (request.dto.GracePeriodMinutes.HasValue)
                rule.GracePeriodMinutes = request.dto.GracePeriodMinutes.Value;

            rule.Status = Domain.Enums.Status.MODIFIED;
            rule.ModifiedAt = DateTime.UtcNow;
            rule.ModifiedUserId = null;

            await _context.SaveChangesAsync(cancellation);

            return new PenaltyRuleDto
            {
                Id = request.dto.Id,
                AbsenceFine = rule.AbsenceFine,
                LateFine = rule.LateFine,
                GracePeriodMinutes = rule.GracePeriodMinutes,
            };
        }
    }
}
