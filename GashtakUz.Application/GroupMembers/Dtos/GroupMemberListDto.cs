namespace GashtakUz.Application.GroupMembers.Dtos
{
    public class GroupMemberListDto
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string UserName { get; set; } = null!;
        public long GroupId { get; set; }
        public int RoleId { get; set; }
        public DateTime JoinedAt { get; set; }
    }
}
