using MediatR;
using GashtakUz.Domain.Entity;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.Groups.Dtos;

namespace GashtakUz.Application.Groups.Commands.CreateGroup
{
    public class CreateGroupHandler : IRequestHandler<CreateGroupCommand, GroupDto>
    {
        private readonly AppDbContext _context;
        public CreateGroupHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<GroupDto> Handle(CreateGroupCommand request, CancellationToken cancellation)
        {
            var group = new Group
            {
                Name = request.dto.Name,
                Description = request.dto.Description,
                Image = request.dto.Image,

                CreatedAt = DateTime.UtcNow,
                CreateUserId = null,
                IsActive = true
            };

            await _context.Groups.AddAsync(group, cancellation);
            await _context.SaveChangesAsync(cancellation);

            return new GroupDto
            {
                Id = group.Id,
                Name = group.Name,
                Description = group.Description,
                Image = group.Image,
            };
        }
    }
}
