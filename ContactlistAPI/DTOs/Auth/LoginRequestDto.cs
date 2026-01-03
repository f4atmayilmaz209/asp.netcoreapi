using System.ComponentModel.DataAnnotations;

namespace ContactlistAPI.DTOs.Auth
{
    public class LoginRequestDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
        [Required]
        [RegularExpression(@"^\d{4}$")]
        public string Password { get; set; } = null!;
    }
}
