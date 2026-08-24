namespace GashtakUz.Application.GroupMembers.Dtos
{
    public class UpdateGroupMemberDlDto
    {
        public long Id { get; set; }
        public long? UserId { get; set; }
        public long? GroupId { get; set; }
        public int? RoleId { get; set; }
    }
}
