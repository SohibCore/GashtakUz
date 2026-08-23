using MediatR;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.Penalties.Dtos;

namespace GashtakUz.Application.Penalties.Commands.UpdatePanlty
{
    public class UpdatePenaltyHandler : IRequestHandler<UpdatePenaltyCommand, PenaltyDto>
    {
        private readonly AppDbContext _context;
        public UpdatePenaltyHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PenaltyDto> Handle(UpdatePenaltyCommand request, CancellationToken cancellation)
        {
            var penalty = await _context.Penalties.SingleOrDefaultAsync(x => x.Id == request.dto.Id && x.Status != Domain.Enums.Status.DELETED && x.IsActive == true, cancellation);

            if (penalty == null)
                throw new Exception("Penalty not found");

            if (request.dto.AttendanceId.HasValue)
                penalty.AttendanceId = request.dto.AttendanceId.Value;

            if (request.dto.Amount.HasValue)
                penalty.Amount = request.dto.Amount.Value;

            if (request.dto.Reason.HasValue)
                penalty.Reason = request.dto.Reason.Value;

            if (request.dto.IsPaid.HasValue)
                penalty.IsPaid = request.dto.IsPaid.Value;

            if (request.dto.PaidDate.HasValue)
                penalty.PaidDate = request.dto.PaidDate.Value;

            penalty.ModifiedAt = DateTime.UtcNow;
            penalty.ModifiedUserId = null;
            await _context.SaveChangesAsync(cancellation);

            return new PenaltyDto
            {
                Id = request.dto.Id,
                AttendanceId = penalty.AttendanceId,
                Amount = penalty.Amount,
                Reason = penalty.Reason,
                IsPaid = penalty.IsPaid,
                PaidDate = penalty.PaidDate,
            };
        }
    }
}
