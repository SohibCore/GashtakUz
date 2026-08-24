using GashtakUz.Domain.Enums;

namespace GashtakUz.Application.Groups.Dtos
{
    public class UpdateGroupDlDto
    {
        public long Id { get; set; }
        public string? Name { get; set; } = null!;
        public string? Description { get; set; } = null!;
        public string? Image { get; set; } = null!;
    }
}
