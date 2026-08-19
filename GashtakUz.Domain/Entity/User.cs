using GashtakUz.Domain.Common;

namespace GashtakUz.Domain.Entity
{
    public class User : BaseEntity
    {
        public long Id { get; set; }
        public string UserName { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string ShortName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? ProfileImage { get; set; } = null!;

        public ICollection<GroupMember> GroupMembers { get; set; } = new List<GroupMember>();
    }
}
