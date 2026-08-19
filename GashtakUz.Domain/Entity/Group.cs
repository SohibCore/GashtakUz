using GashtakUz.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GashtakUz.Domain.Entity
{
    [Table("SYS_GROUP")]
    public class Group : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        [Column("ID")]
        public long Id { get; set; }

        [Column("NAME")]
        public string Name { get; set; } = null!;

        [Column("DESCRIPTION")]
        public string Description { get; set; } = null!;

        [Column("IMAGE")]
        public string Image { get; set; } = null!;
        public ICollection<GroupMember> GroupMembers { get; set; } = new List<GroupMember>();
        public ICollection<Meeting> Meetings { get; set; } = new List<Meeting>();
        public ICollection<PenaltyRule> PenaltyRules { get; set; } = new List<PenaltyRule>();
    }
}
