using MediatR;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.GroupMembers.Dtos;

namespace GashtakUz.Application.GroupMembers.Queries.GetById
{
    public class GetByIdHandler : IRequestHandler<GetByIdQuery, GroupMemberDto>
    {
        private readonly AppDbContext _context;
        public GetByIdHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<GroupMemberDto> Handle(GetByIdQuery request, CancellationToken cancellation)
        {
            var groupMember = await _context.GroupMembers
                .AsNoTracking()
                .Where(x => x.Id == request.Id && x.Status != Domain.Enums.Status.DELETED && x.IsActive == true)
                .Select(x => new GroupMemberDto
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    GroupId = x.GroupId,
                    RoleId = x.RoleId,
                    JoinedAt = x.JoinedAt,
                }).FirstOrDefaultAsync(cancellation);

            if (groupMember == null)
                throw new Exception("Group Member not found");

            return groupMember;
        }
    }
}
