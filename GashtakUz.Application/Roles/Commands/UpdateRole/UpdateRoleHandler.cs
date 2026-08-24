using MediatR;
using GashtakUz.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Application.Roles.Dtos;
using GashtakUz.Infrastructure.DataBase;

namespace GashtakUz.Application.Roles.Commands.UpdateRole
{
    public class UpdateRoleHandler : IRequestHandler<UpdateRoleCommand, RoleDto>
    {
        private readonly AppDbContext _context;
        public UpdateRoleHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<RoleDto> Handle(UpdateRoleCommand request, CancellationToken cancellation)
        {
            var role = await _context.Roles.SingleOrDefaultAsync(x => x.Id == request.dto.Id && x.Status != Status.DELETED && x.IsActive == true, cancellation);

            if (role == null)
                throw new Exception($"User not found : {request.dto.Id}");

            if (!string.IsNullOrWhiteSpace(request.dto.Name))
                role.Name = request.dto.Name;
            if (!string.IsNullOrWhiteSpace(request.dto.Description))
                role.Description = request.dto.Description;

            role.Status = Status.MODIFIED;
            role.ModifiedAt = DateTime.UtcNow;
            role.ModifiedUserId = null;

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
