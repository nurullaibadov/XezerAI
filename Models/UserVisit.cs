namespace XezerAI.Models
{
    public class UserVisit
    {
        public int Id { get; set; }

        public int? UserId { get; set; }
        public User? User { get; set; }

        public string IpAddress { get; set; } = string.Empty;
        public string? UserAgent { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? Page { get; set; }
        public string? Referrer { get; set; }
        public bool IsBot { get; set; } = false;

        public DateTime VisitedAt { get; set; } = DateTime.UtcNow;
    }
}
