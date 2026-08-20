namespace GashtakUz.Application.Users.Dtos
{
    public class UpdateUserDlDto
    {
        public long Id { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string? FullName { get; set; }
        public string? ShortName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? ProfileImage { get; set; }
    }
}
