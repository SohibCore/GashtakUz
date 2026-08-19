using GashtakUz.Domain.Common;

namespace GashtakUz.Domain.Entity
{
    public class Group : BaseEntity
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string? Image { get; set; } = null!;
        public ICollection<GroupMember> GroupMembers { get; set; } = new List<GroupMember>();
        public ICollection<Meeting> Meetings { get; set; } = new List<Meeting>();
        public ICollection<PenaltyRule> PenaltyRules { get; set; } = new List<PenaltyRule>();
    }
}
