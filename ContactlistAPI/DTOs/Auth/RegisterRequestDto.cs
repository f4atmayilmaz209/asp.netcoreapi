using System.ComponentModel.DataAnnotations;

namespace ContactlistAPI.DTOs.Auth
{
    public class RegisterRequestDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
        [Required]
        [MaxLength(15)]
        public string Mobile { get; set; } = null!;
        [Required]
        [RegularExpression(@"^\d{4}$",ErrorMessage="PIN must be exactly 4 digits!")]
        public string Password { get; set; } = null!;
    }
}
