namespace UserAnalyticsSystem.DTOs
{
    public class EventCreateDto
    {
        public string? UserId { get; set; }
        public string? EventType { get; set; }
        public string? Page { get; set; }
    }

    public class EventDto
    {
        public Guid Id { get; set; }
        public string? UserId { get; set; }
        public string? EventType { get; set; }
        public string? Page { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class TopPageDto
    {
        public string? Page { get; set; }
        public int EventCount { get; set; }
    }
}
