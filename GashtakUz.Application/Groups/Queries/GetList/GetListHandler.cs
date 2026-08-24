using MediatR;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Application.Groups.Dtos;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.Groups.Queries.ObjectQueries;

namespace GashtakUz.Application.Groups.Queries.GetList
{
    public class GetListHandler : IRequestHandler<GetListQuery, List<GroupListDto>>
    {
        private readonly AppDbContext _context;
        public GetListHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<GroupListDto>> Handle(GetListQuery request, CancellationToken cancellation)
        {
            var groups = await _context.Groups
                .AsNoTracking()
                .Where(x => x.Status != Domain.Enums.Status.DELETED && x.IsActive == true)
                .Select(x => new GroupListDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    Image = x.Image,
                }).SortFilter(request.filter)
                .ToListAsync(cancellation);

            return groups;
        }
    }
}
