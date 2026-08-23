using MediatR;
using GashtakUz.Domain.Enums;
using GashtakUz.Domain.Entity;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.PenaltyRules.Dtos;

namespace GashtakUz.Application.PenaltyRules.Commands.CreatePenaltyRule
{
    public class CreatePenaltyRuleHandler : IRequestHandler<CreatePenaltyRuleCommand, PenaltyRuleDto>
    {
        private readonly AppDbContext _context;
        public CreatePenaltyRuleHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<PenaltyRuleDto> Handle(CreatePenaltyRuleCommand request, CancellationToken cancellation)
        {
            var rule = new PenaltyRule
            {
                GroupId = request.dto.GroupId,
                AbsenceFine = request.dto.AbsenceFine,
                LateFine = request.dto.LateFine,
                GracePeriodMinutes = request.dto.GracePeriodMinutes,

                Status = Status.CREATED,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                CreateUserId = null
            };

            await _context.PenaltyRules.AddAsync(rule, cancellation);
            await _context.SaveChangesAsync(cancellation);

            return new PenaltyRuleDto
            {
                Id = rule.Id,
                GroupId = rule.GroupId,
                AbsenceFine = rule.AbsenceFine,
                LateFine = rule.LateFine,
                GracePeriodMinutes = rule.GracePeriodMinutes,
            };
        }
    }
}
