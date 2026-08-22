using MediatR;
using GashtakUz.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Application.Users.Dtos;
using GashtakUz.Infrastructure.DataBase;

namespace GashtakUz.Application.Users.Queries.GetById
{
    public class GetByIdHandler : IRequestHandler<GetByIdQuery, UserDto>
    {
        private readonly AppDbContext _context;
        public GetByIdHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<UserDto> Handle(GetByIdQuery request, CancellationToken cancellation)
        {
            var user = await _context.Users
                .AsNoTracking()
                .Where(x => x.Id == request.Id && x.Status != Status.DELETED && x.IsActive == true)
                .Select(x => new UserDto
                {
                    Id = x.Id,
                    UserName = x.UserName,
                    Password = x.Password,
                    FullName = x.FullName,
                    ShortName = x.ShortName,
                    PhoneNumber = x.PhoneNumber,
                    Email = x.Email,
                    ProfileImage = x.ProfileImage
                }).FirstOrDefaultAsync(cancellation);

            if (user == null)
                throw new Exception($"User not found : {request.Id}");

            return user;
        }
    }
}
