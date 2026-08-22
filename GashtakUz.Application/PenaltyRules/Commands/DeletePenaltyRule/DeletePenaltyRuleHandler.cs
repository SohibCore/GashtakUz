using MediatR;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;

namespace GashtakUz.Application.PenaltyRules.Commands.DeletePenaltyRule
{
    public class DeletePenaltyRuleHandler : IRequestHandler<DeletePenaltyRuleCommand, bool>
    {
        private readonly AppDbContext _context;
        public DeletePenaltyRuleHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(DeletePenaltyRuleCommand request, CancellationToken cancellation)
        {
            var rule = await _context.PenaltyRules.SingleOrDefaultAsync(x => x.Id == request.Id && x.Status != Domain.Enums.Status.DELETED && x.IsActive == true, cancellation);

            if (rule == null)
                throw new Exception($"Rule not found : {request.Id}");

            rule.Status = Domain.Enums.Status.DELETED;
            rule.IsActive = false;
            await _context.SaveChangesAsync(cancellation);
            return true;
        }
    }
}
