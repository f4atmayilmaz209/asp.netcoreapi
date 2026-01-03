namespace ContactlistAPI.DTOs
{
    public class UserContactResponseDto
    {
        public int Id { get; set; }
        public string ContactName { get; set; } = null!;
        public string Mobile {  get; set; }= null!;
        public string? SecondaryMobile { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public DateTime? Birthdate { get; set; }
        public List<string> Groups { get; set; }= new();
    }
}
