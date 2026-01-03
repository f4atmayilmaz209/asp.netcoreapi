namespace ContactlistAPI.DTOs.MessageHistory
{
    public class MessageResponseDto
    {
        public int Id { get; set; }
        public string From { get; set; }
        public string To { get; set; }  
        public string MessageText { get; set; }
        public DateTime SendDateTime { get; set; }
    }
}
