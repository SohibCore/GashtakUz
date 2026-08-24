using MediatR;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.GroupMembers.Dtos;

namespace GashtakUz.Application.GroupMembers.Commands.UpdateGroupMember
{
    public class UpdateGroupMemberHandler : IRequestHandler<UpdateGroupMemberCommand, GroupMemberDto>
    {
        private readonly AppDbContext _context;
        public UpdateGroupMemberHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<GroupMemberDto> Handle(UpdateGroupMemberCommand request, CancellationToken cancellation)
        {
            var groupMember = await _context.GroupMembers.SingleOrDefaultAsync(x => x.Id == request.dto.Id && x.Status != Domain.Enums.Status.DELETED && x.IsActive == true, cancellation);

            if (groupMember == null)
                throw new Exception("Group Member not found");

            if (request.dto.UserId.HasValue)
                groupMember.UserId = request.dto.UserId.Value;
            if (request.dto.GroupId.HasValue)
                groupMember.GroupId = request.dto.GroupId.Value;
            if (request.dto.RoleId.HasValue)
                groupMember.RoleId = request.dto.RoleId.Value;

            groupMember.ModifiedAt = DateTime.UtcNow;
            groupMember.ModifiedUserId = null;
            await _context.SaveChangesAsync(cancellation);

            return new GroupMemberDto
            {
                Id = request.dto.Id,
                UserId = groupMember.UserId,
                GroupId = groupMember.GroupId,
                RoleId = groupMember.RoleId,
            };
        }
    }
}
