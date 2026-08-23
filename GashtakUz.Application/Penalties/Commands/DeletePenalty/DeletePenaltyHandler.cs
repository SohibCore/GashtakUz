using MediatR;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;

namespace GashtakUz.Application.Penalties.Commands.DeletePenalty
{
    public class DeletePenaltyHandler : IRequestHandler<DeletePenaltyCommand, bool>
    {
        private readonly AppDbContext _context;
        public DeletePenaltyHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(DeletePenaltyCommand request, CancellationToken cancellation)
        {
            var penalty = await _context.Penalties.SingleOrDefaultAsync(x => x.Id == request.Id && x.Status != Domain.Enums.Status.DELETED && x.IsActive == true, cancellation);

            if (penalty == null)
                throw new Exception($"Penalty not found");

            penalty.Status = Domain.Enums.Status.DELETED;
            penalty.IsActive = false;
            await _context.SaveChangesAsync(cancellation);
            return true;
        }
    }
}
