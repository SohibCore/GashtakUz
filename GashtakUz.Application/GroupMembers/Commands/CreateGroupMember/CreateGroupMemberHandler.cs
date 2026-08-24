using MediatR;
using GashtakUz.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.GroupMembers.Dtos;

namespace GashtakUz.Application.GroupMembers.Commands.CreateGroupMember
{
    public class CreateGroupMemberHandler : IRequestHandler<CreateGroupMemberCommand, GroupMemberDto>
    {
        private readonly AppDbContext _context;
        public CreateGroupMemberHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<GroupMemberDto> Handle(CreateGroupMemberCommand request, CancellationToken cancellation)
        {
            var userId = await _context.GroupMembers.SingleOrDefaultAsync(x => x.UserId == request.dto.UserId);
            if (userId != null)
                throw new Exception("This user already exists");

            var groupMember = new GroupMember
            {
                UserId = request.dto.UserId,
                GroupId = request.dto.GroupId,
                RoleId = request.dto.RoleId,
                JoinedAt = DateTime.UtcNow,
            };

            await _context.GroupMembers.AddAsync(groupMember, cancellation);
            await _context.SaveChangesAsync(cancellation);

            return new GroupMemberDto
            {
                Id = groupMember.Id,
                UserId = groupMember.UserId,
                GroupId = groupMember.GroupId,
                RoleId = groupMember.RoleId,
                JoinedAt = DateTime.UtcNow,
            };
        }
    }
}
