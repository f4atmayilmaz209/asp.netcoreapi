using System.ComponentModel.DataAnnotations;

namespace ContactlistAPI.DTOs
{
    public class UpdateUserContactDto
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public int UserId { get; set; }
        [Required]
        [MaxLength(100)]
        public string ContactName { get; set; } = null!;
        [Required]
        [MaxLength(15)]
        public string Mobile {  get; set; }=null!;
        [MaxLength(15)]
        public string SecondaryMobile { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public string? Address { get; set; }
        public DateTime? Birthdate { get; set; }
        public List<int> GroupIds { get; set; } = new();
    }
}
