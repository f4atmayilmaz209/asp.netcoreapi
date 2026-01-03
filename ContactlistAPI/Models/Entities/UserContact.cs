using System.ComponentModel.DataAnnotations;

namespace ContactlistAPI.Models.Entities
{
    public class UserContact
    {
        public int Id { get; set; }
        [Required]
        public int UserId {  get; set; }
        [Required]
        [MaxLength(100)]
        public string ContactName { get; set; } = null;
        [Required]
        [MaxLength(15)]
        public string Mobile { get; set; } = null;
        [MaxLength(15)]
        public string SecondaryMobile { get; set; }
        [MaxLength(150)]
        [EmailAddress]
        public string? Email { get; set; }
        [MaxLength(250)]
        public string? Address { get; set; }
        public DateTime? Birthdate  { get; set; }
        public User User { get; set; } = null!;
        public ICollection<UserGroupContact> UserGroupContacts { get; set; } = new List<UserGroupContact>();

    }
}
