using System.ComponentModel.DataAnnotations;

namespace XezerAI.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }

        public int SessionId { get; set; }
        public ChatSession Session { get; set; } = null!;

        [Required]
        public string Role { get; set; } = "user"; // "user" or "assistant"

        [Required]
        public string Content { get; set; } = string.Empty;

        public string? Model { get; set; }
        public int? TokensUsed { get; set; }
        public int? PromptTokens { get; set; }
        public int? CompletionTokens { get; set; }
        public double? ResponseTimeMs { get; set; }

        public bool IsLiked { get; set; } = false;
        public bool IsDisliked { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
