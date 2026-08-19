using GashtakUz.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GashtakUz.Domain.Entity
{
    [Table("SYS_ROLE")]
    public class Role : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        [Column("ID")]
        public int Id { get; set; }

        [Column("NAME")]
        public string Name { get; set; } = null!;

        [Column("DESCRIPTION")]
        public string? Description { get; set; } = null!;

        public ICollection<GroupMember> GroupMembers { get; set; } = new List<GroupMember>();
    }
}
