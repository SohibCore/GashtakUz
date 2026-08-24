using MediatR;
using GashtakUz.Domain.Enums;
using GashtakUz.Application.Users.Dtos;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;

namespace GashtakUz.Application.Users.Commands.UpdateUser
{
    public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, UserDto>
    {
        private readonly AppDbContext _context;
        public UpdateUserHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellation)
        {
            var user = await _context.Users.SingleOrDefaultAsync(x => x.Id == request.dto.Id && x.Status != Status.DELETED && x.IsActive == true, cancellation);

            if (user == null)
                throw new Exception($"User not found : {request.dto.Id}");

            if (request.dto.UserName != null)
                user.UserName = request.dto.UserName;

            if (request.dto.Password != null)
                user.Password = request.dto.Password;

            if (request.dto.FullName != null)
                user.FullName = request.dto.FullName;

            if (request.dto.ShortName != null)
                user.ShortName = request.dto.ShortName;

            if (request.dto.PhoneNumber != null)
                user.PhoneNumber = request.dto.PhoneNumber;

            if (request.dto.Email != null)
                user.Email = request.dto.Email;

            if (request.dto.ProfileImage != null)
                user.ProfileImage = request.dto.ProfileImage;

            user.ModifiedAt = DateTime.UtcNow;
            user.ModifiedUserId = null;
            user.Status = Status.MODIFIED;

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
