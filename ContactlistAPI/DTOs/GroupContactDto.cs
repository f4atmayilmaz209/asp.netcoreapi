using System.ComponentModel.DataAnnotations;

namespace ContactlistAPI.DTOs
{
    public class GroupContactDto
    {
        [Required]
        public int UserId { get; set; }
        [Required]
        public int UserGroupId { get; set; }
        [Required]
        public int UserContactId{ get; set; }

    }
}
