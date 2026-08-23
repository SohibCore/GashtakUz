using MediatR;
using GashtakUz.Domain.Entity;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.Penalties.Dtos;

namespace GashtakUz.Application.Penalties.Commands.CreatePenalty
{
    public class CreatePenaltyHandler : IRequestHandler<CreatePenaltyCommand, PenaltyDto>
    {
        private readonly AppDbContext _context;
        public CreatePenaltyHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PenaltyDto> Handle(CreatePenaltyCommand request, CancellationToken cancellation)
        {
            var penalty = new Penalty
            {
                AttendanceId = request.dto.AttendanceId,
                Amount = request.dto.Amount,
                Reason = request.dto.Reason,
                IsPaid = request.dto.IsPaid,
                PaidDate = request.dto.PaidDate,

                Status = Domain.Enums.Status.CREATED,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                CreateUserId = null
            };

            await _context.Penalties.AddAsync(penalty, cancellation);
            await _context.SaveChangesAsync(cancellation);
            return new PenaltyDto
            {
                Id = penalty.Id,
                Amount = penalty.Amount,
                Reason = penalty.Reason,
                AttendanceId = penalty.AttendanceId,
                IsPaid = penalty.IsPaid,
                PaidDate = penalty.PaidDate,
            };
        }
    }
}
