using System.ComponentModel.DataAnnotations;

namespace ContactlistAPI.DTOs.MessageHistory
{
    public class CreateMessageDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [MaxLength(15)]
        public string MessageFrom { get; set; } = null!;
        [Required]
        [MaxLength(15)]
        public string MessageTo { get; set; } = null!;

        [Required]
        public string MessageText { get; set; } = null!;

        
    }
}
