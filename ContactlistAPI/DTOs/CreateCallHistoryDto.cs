using System.ComponentModel.DataAnnotations;

namespace ContactlistAPI.DTOs
{
    public class CreateCallHistoryDto
    {
        [Required]
        public int UserId { get; set; }
        [Required]
        [MaxLength(15)]
        public string CallFrom { get; set; } = null!;
        [Required]
        [MaxLength(15)]
        public string CallTo { get; set; } = null!;
        [Required]
        public DateTime CallStartDateTime { get; set; }
        [Required]
        public DateTime? CallEndDateTime { get; set; }

    }
}
