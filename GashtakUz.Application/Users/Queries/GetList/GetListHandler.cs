using MediatR;
using GashtakUz.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Application.Users.Dtos;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.Users.Queries.ObjectQueires;

namespace GashtakUz.Application.Users.Queries.GetList
{
    public class GetListHandler : IRequestHandler<GetListQuery, List<UserListDto>>
    {
        private readonly AppDbContext _context;
        public GetListHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<UserListDto>> Handle(GetListQuery request, CancellationToken cancellation)
        {
            var users = await _context.Users
                .AsNoTracking()
                .Where(x => x.Status != Status.DELETED && x.IsActive == true)
                .Select(x => new UserListDto
                {
                    Id = x.Id,
                    UserName = x.UserName,
                    Password = x.Password,
                    FullName = x.FullName,
                    ShortName = x.ShortName,
                    PhoneNumber = x.PhoneNumber,
                    Email = x.Email,
                }).SortFilter(request.filter)
                .ToListAsync(cancellation);

            return users;
        }
    }
}
