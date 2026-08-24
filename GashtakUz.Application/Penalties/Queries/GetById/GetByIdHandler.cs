using MediatR;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.Penalties.Dtos;

namespace GashtakUz.Application.Penalties.Queries.GetById
{
    public class GetByIdHandler : IRequestHandler<GetByIdQuery, PenaltyDto>
    {
        private readonly AppDbContext _context;
        public GetByIdHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<PenaltyDto> Handle(GetByIdQuery request, CancellationToken cancellation)
        {
            var penalty = await _context.Penalties
                .AsNoTracking()
                .Where(x => x.Id == request.Id && x.Status != Domain.Enums.Status.DELETED && x.IsActive == true)
                .Select(x => new PenaltyDto
                {
                    Id = x.Id,
                    AttendanceId = x.AttendanceId,
                    Amount = x.Amount,
                    IsPaid = x.IsPaid,
                    PaidDate = x.PaidDate,
                    Reason = x.Reason,
                }).FirstOrDefaultAsync(cancellation);

            if (penalty == null)
                throw new Exception("Penalty not found");

            return penalty;
        }
    }
}
