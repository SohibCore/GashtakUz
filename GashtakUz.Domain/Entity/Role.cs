using GashtakUz.Domain.Common;
using GashtakUz.Domain.Enums;

namespace GashtakUz.Domain.Entity
{
    public class Role : BaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public Status Status { get; set; }
        public string? Description { get; set; } = null!;

        public ICollection<GroupMember> GroupMembers { get; set; } = new List<GroupMember>();
    }
}
