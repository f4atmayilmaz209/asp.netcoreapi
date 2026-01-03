using System.ComponentModel.DataAnnotations;

namespace ContactlistAPI.Models.Entities
{
    public class User
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;
        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = null!;
        [Required]
        [MaxLength(15)]
        public string Mobile { get; set; } = null!;
        [Required]
        public string Password { get; set; } = null!;
        public bool IsActive { get; set; } = true;

        public ICollection<UserContact> UserContacts { get; set; }= new List<UserContact>();
        public ICollection<UserGroup> UserGroups { get; set; } = new List<UserGroup>();
        public ICollection<CallHistory> CallHistories { get; set; } = new List<CallHistory>();
        public ICollection<MessageHistory> MessageHistories { get; set; } = new List<MessageHistory>();


    }
}
