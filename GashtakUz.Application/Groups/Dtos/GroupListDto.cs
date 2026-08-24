namespace GashtakUz.Application.Groups.Dtos
{
    public class GroupListDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; } = null!;
        public string? Image { get; set; } = null!;
    }
}
