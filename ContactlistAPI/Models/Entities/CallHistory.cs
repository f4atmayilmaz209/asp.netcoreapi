using System.ComponentModel.DataAnnotations;

namespace ContactlistAPI.Models.Entities
{
    public class CallHistory
    {
        public int Id { get; set; }
        [Required]
        public int UserId { get; set; }
        [Required]
        [MaxLength(15)]
        public string CallFrom { get; set; } = null!;
        [Required]
        [MaxLength(15)]
        public string CallTo { get; set; } = null!;
        [Required]
        public DateTime CallStartDateTime {get;set;}
        public DateTime? CallEndDateTime {get;set;}
        public User User { get; set; } = null!;

    }
}
