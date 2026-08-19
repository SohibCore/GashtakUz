using GashtakUz.Domain.Common;

namespace GashtakUz.Domain.Entity
{
    public class GroupMember : BaseEntity
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public long GroupId { get; set; }
        public int RoleId { get; set; }
        public DateTime JoinedAt { get; set; }

        public User User { get; set; } = null!;
        public Group Group { get; set; } = null!;
        public Role Role { get; set; } = null!;
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
}
