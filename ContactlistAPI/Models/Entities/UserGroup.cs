namespace ContactlistAPI.Models.Entities
{
    public class UserGroup
    {
        public int Id { get; set; }
        public string GroupName { get; set; } = null!;
        public int UserId { get; set; }
        public User User { get; set; } = null!; 
        public ICollection<UserGroupContact> UserGroupContacts { get; set; } = new List<UserGroupContact>();
    }
}
