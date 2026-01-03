namespace ContactlistAPI.Models.Entities
{
    public class UserGroupContact
    {
        public int Id { get; set; }
        public int UserGroupId { get; set; }
        public int UserContactId { get; set; }

        //Navigation Properties
        public UserGroup UserGroup { get; set; } = null!;
        public UserContact UserContact { get; set; } = null!;
    }
}
