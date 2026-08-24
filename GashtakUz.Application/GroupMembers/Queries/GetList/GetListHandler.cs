using MediatR;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.GroupMembers.Dtos;
using GashtakUz.Application.GroupMembers.Queries.ObjectQueries;

namespace GashtakUz.Application.GroupMembers.Queries.GetList
{
    public class GetListHandler : IRequestHandler<GetListQuery, List<GroupMemberListDto>>
    {
        private readonly AppDbContext _context;
        public GetListHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<GroupMemberListDto>> Handle(GetListQuery request, CancellationToken cancellation)
        {
            var members = await _context.GroupMembers
                .AsNoTracking()
                .Where(x => x.Status != Domain.Enums.Status.DELETED && x.IsActive == true)
                .Select(x => new GroupMemberListDto
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    GroupId = x.GroupId,
                    RoleId = x.RoleId,
                    JoinedAt = x.JoinedAt,
                }).SortFilter(request.filter)
                .ToListAsync(cancellation);

            return members;
        }
    }
}
