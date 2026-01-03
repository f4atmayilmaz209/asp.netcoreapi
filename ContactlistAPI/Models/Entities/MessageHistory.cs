using System.ComponentModel.DataAnnotations;

namespace ContactlistAPI.Models.Entities
{
    public class MessageHistory
    {
        public int Id { get; set; }
        [Required]
        public int UserId {  get; set; }
        [Required]
        [MaxLength(15)]
        public string MessageFrom { get; set; } = null!;
        [Required]
        [MaxLength(15)]
        public string MessageTo { get; set; } = null!;
        [Required]
        public string MessageText { get; set; } = null!;
        public DateTime SendDateTime { get; set; } = DateTime.UtcNow;
        public User User { get; set; } = null!;

    }
}
