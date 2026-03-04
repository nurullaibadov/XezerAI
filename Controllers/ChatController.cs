using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using XezerAI.Data;
using XezerAI.Models;
using XezerAI.Services;
using XezerAI.ViewModels;

namespace XezerAI.Controllers
{
    [Authorize]
    public class ChatController : Controller
    {
        private readonly AppDbContext _db;
        private readonly AiService _aiService;

        public ChatController(AppDbContext db, AiService aiService)
        {
            _db = db;
            _aiService = aiService;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        // GET: /Chat
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            var sessions = await _db.ChatSessions
                .Where(s => s.UserId == userId && !s.IsArchived)
                .OrderByDescending(s => s.UpdatedAt)
                .Take(50)
                .ToListAsync();

            var models = await _db.AiModels.Where(m => m.IsActive).ToListAsync();

            var vm = new ChatViewModel
            {
                Sessions = sessions,
                AvailableModels = models
            };

            return View(vm);
        }

        // GET: /Chat/Session/{id}
        public async Task<IActionResult> Session(int id)
        {
            var userId = GetUserId();
            var session = await _db.ChatSessions
                .Include(s => s.Messages)
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

            if (session == null) return RedirectToAction("Index");

            var sessions = await _db.ChatSessions
                .Where(s => s.UserId == userId && !s.IsArchived)
                .OrderByDescending(s => s.UpdatedAt)
                .Take(50)
                .ToListAsync();

            var models = await _db.AiModels.Where(m => m.IsActive).ToListAsync();

            var vm = new ChatViewModel
            {
                Sessions = sessions,
                CurrentSession = session,
                Messages = session.Messages.OrderBy(m => m.CreatedAt).ToList(),
                AvailableModels = models,
                SelectedModel = session.Model
            };

            return View("Index", vm);
        }

        // POST: /Chat/NewSession
        [HttpPost]
        public async Task<IActionResult> NewSession()
        {
            var userId = GetUserId();
            var session = new ChatSession
            {
                UserId = userId,
                Title = "Yeni Söhbət",
                Model = "llama-3.3-70b-versatile",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _db.ChatSessions.Add(session);
            await _db.SaveChangesAsync();
            return Json(new { success = true, sessionId = session.Id });
        }

        // POST: /Chat/Send
        [HttpPost]
        public async Task<IActionResult> Send([FromBody] SendMessageDto dto)
        {
            var userId = GetUserId();
            var user = await _db.Users.FindAsync(userId);
            if (user == null) return Unauthorized();

            var today = DateTime.UtcNow.Date;
            var todayCount = await _db.ChatMessages
                .CountAsync(m => m.Session.UserId == userId && m.Role == "user" && m.CreatedAt.Date == today);

            if (todayCount >= user.DailyMessageLimit)
                return Json(new { success = false, error = "Günlük mesaj limitiniz dolub." });

            ChatSession? session;
            if (dto.SessionId > 0)
            {
                session = await _db.ChatSessions
                    .Include(s => s.Messages)
                    .FirstOrDefaultAsync(s => s.Id == dto.SessionId && s.UserId == userId);
                if (session == null)
                    return Json(new { success = false, error = "Sessiya tapılmadı." });
            }
            else
            {
                session = new ChatSession
                {
                    UserId = userId,
                    Title = dto.Message.Length > 50 ? dto.Message[..50] + "..." : dto.Message,
                    Model = dto.Model ?? "llama-3.3-70b-versatile",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _db.ChatSessions.Add(session);
                await _db.SaveChangesAsync();
            }

            var history = session.Messages
                .OrderBy(m => m.CreatedAt)
                .Select(m => (m.Role, m.Content))
                .ToList();

            var userMsg = new ChatMessage
            {
                SessionId = session.Id,
                Role = "user",
                Content = dto.Message,
                CreatedAt = DateTime.UtcNow
            };
            _db.ChatMessages.Add(userMsg);

            var startTime = DateTime.UtcNow;
            var (aiResponse, tokens) = await _aiService.ChatAsync(history, dto.Message, session.Model);
            var responseTime = (DateTime.UtcNow - startTime).TotalMilliseconds;

            var aiMsg = new ChatMessage
            {
                SessionId = session.Id,
                Role = "assistant",
                Content = aiResponse,
                Model = session.Model,
                TokensUsed = tokens,
                ResponseTimeMs = responseTime,
                CreatedAt = DateTime.UtcNow
            };
            _db.ChatMessages.Add(aiMsg);

            session.UpdatedAt = DateTime.UtcNow;
            user.MessageCount++;

            await _db.SaveChangesAsync();

            return Json(new
            {
                success = true,
                sessionId = session.Id,
                message = aiResponse,
                messageId = aiMsg.Id,
                tokens
            });
        }

        // POST: /Chat/DeleteSession/{id}
        [HttpPost]
        public async Task<IActionResult> DeleteSession(int id)
        {
            var userId = GetUserId();
            var session = await _db.ChatSessions
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);
            if (session == null) return Json(new { success = false });

            _db.ChatSessions.Remove(session);
            await _db.SaveChangesAsync();
            return Json(new { success = true });
        }

        // POST: /Chat/Feedback
        [HttpPost]
        public async Task<IActionResult> Feedback([FromBody] FeedbackDto dto)
        {
            var msg = await _db.ChatMessages.FindAsync(dto.MessageId);
            if (msg == null) return Json(new { success = false });

            msg.IsLiked = dto.IsLike;
            msg.IsDisliked = !dto.IsLike;
            await _db.SaveChangesAsync();
            return Json(new { success = true });
        }
    }

    public class SendMessageDto
    {
        public int SessionId { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Model { get; set; }
    }

    public class FeedbackDto
    {
        public int MessageId { get; set; }
        public bool IsLike { get; set; }
    }
}