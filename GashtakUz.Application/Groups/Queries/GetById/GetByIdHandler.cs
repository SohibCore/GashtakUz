using MediatR;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Infrastructure.DataBase;
using GashtakUz.Application.Groups.Dtos;

namespace GashtakUz.Application.Groups.Queries.GetById
{
    public class GetByIdHandler : IRequestHandler<GetByIdQuery, GroupDto>
    {
        private readonly AppDbContext _context;
        public GetByIdHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<GroupDto> Handle(GetByIdQuery request, CancellationToken cancellation)
        {
            var group = await _context.Groups
                .AsNoTracking()
                .Where(x => x.Id == request.Id && x.Status != Domain.Enums.Status.DELETED && x.IsActive == true)
                .Select(x => new GroupDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    Image = x.Image,
                }).FirstOrDefaultAsync(cancellation);

            if (group == null)
                throw new Exception("Group not found");

            return group;
        }
    }
}
