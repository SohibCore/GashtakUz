using GashtakUz.Domain.Enums;

namespace GashtakUz.Application.GroupMembers.Dtos
{
    public class CreateGroupMemberDlDto
    {
        public long UserId { get; set; }
        public long GroupId { get; set; }
        public int RoleId { get; set; }
        public DateTime JoinedAt { get; set; }
    }
}
