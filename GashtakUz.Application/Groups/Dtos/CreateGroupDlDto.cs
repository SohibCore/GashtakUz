using GashtakUz.Domain.Enums;

namespace GashtakUz.Application.Groups.Dtos
{
    public class CreateGroupDlDto
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; } = null!;
        public string? Image { get; set; } = null!;
    }
}
