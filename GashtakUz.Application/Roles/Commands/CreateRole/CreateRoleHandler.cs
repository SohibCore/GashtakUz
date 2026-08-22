using MediatR;
using GashtakUz.Domain.Enums;
using GashtakUz.Domain.Entity;
using GashtakUz.Application.Roles.Dtos;
using GashtakUz.Infrastructure.DataBase;

namespace GashtakUz.Application.Roles.Commands.CreateRole
{
    public class CreateRoleHandler : IRequestHandler<CreateRoleCommand, RoleDto>
    {
        private readonly AppDbContext _context;
        public CreateRoleHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<RoleDto> Handle(CreateRoleCommand request, CancellationToken cancellation)
        {
            var role = new Role
            {
                Name = request.dto.Name,
                Description = request.dto.Description,
                Status = Status.CREATED,

                CreatedAt = DateTime.UtcNow,
                CreateUserId = null,
                IsActive = true
            };
            await _context.Roles.AddAsync(role);
            await _context.SaveChangesAsync(cancellation);

            return new RoleDto
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description,
            };
        }
    }
}
