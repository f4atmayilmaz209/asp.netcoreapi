using System.ComponentModel.DataAnnotations;

namespace ContactlistAPI.DTOs
{
    public class UpdateUserGroupDto
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public int UserId { get; set; }
        [Required]
        [MaxLength(100)]
        public string GroupName { get; set; } = null!;
        
    }
}
