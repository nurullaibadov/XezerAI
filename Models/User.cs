using System.ComponentModel.DataAnnotations;

namespace XezerAI.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public string Role { get; set; } = "User"; // "User" or "Admin"

        public bool IsEmailVerified { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public bool IsBanned { get; set; } = false;

        public string? ProfilePicture { get; set; }
        public string? ResetPasswordToken { get; set; }
        public DateTime? ResetPasswordExpiry { get; set; }
        public string? EmailVerificationToken { get; set; }

        public int MessageCount { get; set; } = 0;
        public int DailyMessageLimit { get; set; } = 50;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }
        public string? LastLoginIp { get; set; }

        public ICollection<ChatSession> ChatSessions { get; set; } = new List<ChatSession>();
        public ICollection<UserVisit> Visits { get; set; } = new List<UserVisit>();
    }
}
