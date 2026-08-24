using MediatR;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.Groups.Dtos;

namespace GashtakUz.Application.Groups.Commands.UpdateGroup
{
    public class UpdateGroupHandler : IRequestHandler<UpdateGroupCommand, GroupDto>
    {
        private readonly AppDbContext _context;
        public UpdateGroupHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<GroupDto> Handle(UpdateGroupCommand request, CancellationToken cancellation)
        {
            var group = await _context.Groups.SingleOrDefaultAsync(x => x.Id == request.dto.Id && x.Status != Domain.Enums.Status.DELETED && x.IsActive == true, cancellation);

            if (group == null)
                throw new Exception("Group not found");

            if (!string.IsNullOrWhiteSpace(request.dto.Name))
                group.Name = request.dto.Name;
            if (!string.IsNullOrWhiteSpace(request.dto.Description))
                group.Description = request.dto.Description;
            if (!string.IsNullOrWhiteSpace(request.dto.Image))
                group.Image = request.dto.Image;

            group.ModifiedAt = DateTime.UtcNow;
            group.ModifiedUserId = null;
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
