namespace ContactlistAPI.DTOs.Auth
{
    public class AuthResponseDto
    {
        public int UserId { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        //jwt fields
        public string Token { get; set; } = null!;
        public DateTime TokenExpiry { get; set; }
    }
}
