using MediatR;
using GashtakUz.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using GashtakUz.Application.Roles.Dtos;
using GashtakUz.Infrastructure.DataBase;

namespace GashtakUz.Application.Roles.Queries.GetById
{
    public class GetByIdHandler : IRequestHandler<GetByIdQuery, RoleDto>
    {
        private readonly AppDbContext _context;
        public GetByIdHandler(AppDbContext context)
        {
            _context = context;
        }
        public async Task<RoleDto> Handle(GetByIdQuery request, CancellationToken cancellation)
        {
            var user = await _context.Roles
                .AsNoTracking()
                .Where(x => x.Id == request.Id && x.Status != Status.DELETED && x.IsActive == true)
                .Select(x => new RoleDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                }).FirstOrDefaultAsync(cancellation);

            if (user == null)
                throw new Exception($"User not found : {request.Id}");

            return user;
        }
    }
}
