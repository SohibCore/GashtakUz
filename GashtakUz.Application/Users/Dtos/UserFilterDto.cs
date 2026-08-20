namespace GashtakUz.Application.Users.Dtos
{
    public class UserFilterDto
    {
        public long? Id { get; set; }
        public string? UserName { get; set; } = null!;
        public string? FullName { get; set; } = null!;
    }
}
