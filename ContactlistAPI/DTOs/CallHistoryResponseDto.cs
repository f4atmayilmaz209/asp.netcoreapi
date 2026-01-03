namespace ContactlistAPI.DTOs
{
    public class CallHistoryResponseDto
    {
        public int Id { get; set; }
        public string CallFrom { get; set; } = null!;
        public string CallTo { get; set; } = null!;
        public DateTime CallStartDateTime { get; set; }
        public DateTime CallEndDateTime { get; set; }
        public int DurationInSeconds { get; set; }
            
    }
}
