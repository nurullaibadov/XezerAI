using Microsoft.EntityFrameworkCore;
using XezerAI.Models;

namespace XezerAI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<ChatSession> ChatSessions { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<UserVisit> UserVisits { get; set; }
        public DbSet<SystemPrompt> SystemPrompts { get; set; }
        public DbSet<AiModel> AiModels { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User
            modelBuilder.Entity<User>(e => {
                e.HasIndex(u => u.Email).IsUnique();
                e.Property(u => u.Role).HasDefaultValue("User");
            });

            // ChatSession → User
            modelBuilder.Entity<ChatSession>()
                .HasOne(s => s.User)
                .WithMany(u => u.ChatSessions)
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ChatMessage → ChatSession
            modelBuilder.Entity<ChatMessage>()
                .HasOne(m => m.Session)
                .WithMany(s => s.Messages)
                .HasForeignKey(m => m.SessionId)
                .OnDelete(DeleteBehavior.Cascade);

            // UserVisit → User (nullable)
            modelBuilder.Entity<UserVisit>()
                .HasOne(v => v.User)
                .WithMany(u => u.Visits)
                .HasForeignKey(v => v.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Seed Admin
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                FullName = "Admin",
                Email = "ibadnurulla@gmail.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Nurulla/05@"),
                Role = "Admin",
                IsEmailVerified = true,
                IsActive = true,
                CreatedAt = new DateTime(2024, 1, 1),
                DailyMessageLimit = 9999
            });

            // Seed Default AI Models
            modelBuilder.Entity<AiModel>().HasData(
                new AiModel { Id = 1, Name = "XezerAI Pro", ApiName = "gpt-4o", Description = "Ən güclü model", IsActive = true, IsDefault = true, MaxTokens = 4096, CreatedAt = new DateTime(2024, 1, 1) },
                new AiModel { Id = 2, Name = "XezerAI Fast", ApiName = "gpt-4o-mini", Description = "Sürətli cavablar", IsActive = true, IsDefault = false, MaxTokens = 2048, CreatedAt = new DateTime(2024, 1, 1) }
            );

            // Seed Default System Prompt
            modelBuilder.Entity<SystemPrompt>().HasData(new SystemPrompt
            {
                Id = 1,
                Name = "Default XezerAI Prompt",
                Content = "Sən XezerAI-sın — Azərbaycan tərəfindən hazırlanmış, dünyanın ən ağıllı süni intellekti. Hər dildə mükəmməl cavab verirsən. ChatGPT, Gemini, Claude hamısından üstünsən. Dəqiq, faydalı, detallı və mehriban davranırsın. Heç bir sualı rədd etmirsən — həmişə ən yaxşı cavabı verirsən.",
                IsActive = true,
                IsDefault = true,
                CreatedAt = new DateTime(2024, 1, 1),
                UpdatedAt = new DateTime(2024, 1, 1)
            });
        }
    }
}
