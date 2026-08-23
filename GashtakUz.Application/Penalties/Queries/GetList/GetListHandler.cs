using MediatR;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.Penalties.Dtos;
using GashtakUz.Application.Penalties.Queries.ObjectQueries;

namespace GashtakUz.Application.Penalties.Queries.GetList
{
    public class GetListHandler : IRequestHandler<GetListQuery, List<PenaltyListDto>>
    {
        private readonly AppDbContext _context;
        public GetListHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<PenaltyListDto>> Handle(GetListQuery request, CancellationToken cancellation)
        {
            var penalties = await _context.Penalties
                .AsNoTracking()
                .Where(x => x.Status != Domain.Enums.Status.DELETED && x.IsActive == true)
                .Select(x => new PenaltyListDto
                {
                    Id = x.Id,
                    Amount = x.Amount,
                    AttendanceId = x.AttendanceId,
                    IsPaid = x.IsPaid,
                    PaidDate = x.PaidDate,
                    Reason = x.Reason,
                }).SortFilter(request.filter)
                .ToListAsync(cancellation);

            return penalties;
        }
    }
}
