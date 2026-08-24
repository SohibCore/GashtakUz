using GashtakUz.Domain.Common;
using GashtakUz.Domain.Enums;

namespace GashtakUz.Domain.Entity
{
    public class Group : BaseEntity
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; } = null!;
        public Status Status { get; set; }
        public string? Image { get; set; } = null!;
        public ICollection<GroupMember> GroupMembers { get; set; } = new List<GroupMember>();
        public ICollection<Meeting> Meetings { get; set; } = new List<Meeting>();
        public ICollection<PenaltyRule> PenaltyRules { get; set; } = new List<PenaltyRule>();
    }
}
