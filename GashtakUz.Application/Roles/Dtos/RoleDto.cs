using GashtakUz.Domain.Enums;

namespace GashtakUz.Application.Roles.Dtos
{
    public class RoleDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public Status Status { get; set; }
        public string? Description { get; set; } = null!;
    }
}
