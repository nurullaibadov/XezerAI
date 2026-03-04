using System.ComponentModel.DataAnnotations;

namespace XezerAI.Models
{
    public class ChatSession
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        [MaxLength(200)]
        public string Title { get; set; } = "New Chat";

        public string Model { get; set; } = "gpt-4o";
        public bool IsArchived { get; set; } = false;
        public bool IsPinned { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
    }
}
