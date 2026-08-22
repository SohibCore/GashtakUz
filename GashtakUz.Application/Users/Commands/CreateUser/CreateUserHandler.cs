using MediatR;
using GashtakUz.Domain.Entity;
using GashtakUz.Application.Users.Dtos;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Domain.Enums;

namespace GashtakUz.Application.Users.Commands.CreateUser
{
    public class CreateUserHandler : IRequestHandler<CreateUserCommand, UserDto>
    {
        private readonly AppDbContext _context;
        public CreateUserHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<UserDto> Handle(CreateUserCommand reuqest, CancellationToken cancellation)
        {
            var user = new User
            {
                UserName = reuqest.dto.UserName,
                Password = reuqest.dto.Password,
                FullName = reuqest.dto.FullName,
                ShortName = reuqest.dto.ShortName,
                PhoneNumber = reuqest.dto.PhoneNumber,
                Email = reuqest.dto.Email,
                ProfileImage = reuqest.dto.ProfileImage,
                Status = Status.CREATED,

                CreatedAt = DateTime.UtcNow,
                CreateUserId = null
            };

            await _context.Users.AddAsync(user, cancellation);
            await _context.SaveChangesAsync(cancellation);

            return new UserDto
            {
                Id = user.Id,
                UserName = user.UserName,
                Password = user.Password,
                FullName = user.FullName,
                ShortName = user.ShortName,
                PhoneNumber = user.PhoneNumber,
                Email = user.Email,
                ProfileImage = user.ProfileImage,
            };
        }
    }
}
