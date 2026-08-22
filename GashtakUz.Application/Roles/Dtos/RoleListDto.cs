using GashtakUz.Domain.Enums;

namespace GashtakUz.Application.Roles.Dtos
{
    public class RoleListDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; } = null!;
    }
}
