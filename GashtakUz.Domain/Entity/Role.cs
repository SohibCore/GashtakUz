using GashtakUz.Domain.Common;

namespace GashtakUz.Domain.Entity
{
    public class Role : BaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; } = null!;

        public ICollection<GroupMember> GroupMembers { get; set; } = new List<GroupMember>();
    }
}
