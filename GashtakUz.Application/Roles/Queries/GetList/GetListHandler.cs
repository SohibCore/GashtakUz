using MediatR;
using GashtakUz.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Application.Roles.Dtos;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.Roles.Queries.ObjectQueries;

namespace GashtakUz.Application.Roles.Queries.GetList
{
    public class GetListHandler : IRequestHandler<GetListQuery, List<RoleListDto>>
    {
        private readonly AppDbContext _context;
        public GetListHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<RoleListDto>> Handle(GetListQuery request, CancellationToken cancellation)
        {
            var users = await _context.Roles
                .AsNoTracking()
                .Where(x => x.Status != Status.DELETED && x.IsActive == true)
                .Select(x => new RoleListDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description
                }).SortFilter(request.filter)
                .ToListAsync(cancellation);

            return users;
        }
    }
}
