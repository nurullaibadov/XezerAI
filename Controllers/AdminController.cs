using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using XezerAI.Data;
using XezerAI.Models;

namespace XezerAI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;

        public AdminController(AppDbContext db)
        {
            _db = db;
        }

        // GET: /Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var totalUsers = await _db.Users.CountAsync(u => u.Role != "Admin");
            var totalMessages = await _db.ChatMessages.CountAsync();
            var totalSessions = await _db.ChatSessions.CountAsync();
            var todayVisits = await _db.UserVisits.CountAsync(v => v.VisitedAt.Date == DateTime.UtcNow.Date && !v.IsBot);
            var totalVisits = await _db.UserVisits.CountAsync(v => !v.IsBot);
            var unreadMessages = await _db.ContactMessages.CountAsync(m => !m.IsRead);

            var recentVisits = await _db.UserVisits
                .OrderByDescending(v => v.VisitedAt)
                .Take(20)
                .ToListAsync();

            var recentUsers = await _db.Users
                .Where(u => u.Role != "Admin")
                .OrderByDescending(u => u.CreatedAt)
                .Take(10)
                .ToListAsync();

            // Last 7 days message stats
            var last7Days = Enumerable.Range(0, 7)
                .Select(i => DateTime.UtcNow.Date.AddDays(-i))
                .ToList();

            ViewBag.TotalUsers = totalUsers;
            ViewBag.TotalMessages = totalMessages;
            ViewBag.TotalSessions = totalSessions;
            ViewBag.TodayVisits = todayVisits;
            ViewBag.TotalVisits = totalVisits;
            ViewBag.UnreadMessages = unreadMessages;
            ViewBag.RecentVisits = recentVisits;
            ViewBag.RecentUsers = recentUsers;

            return View();
        }

        // GET: /Admin/Users
        public async Task<IActionResult> Users(string? search, int page = 1)
        {
            var query = _db.Users.Where(u => u.Role != "Admin").AsQueryable();
            if (!string.IsNullOrEmpty(search))
                query = query.Where(u => u.Email.Contains(search) || u.FullName.Contains(search));

            var total = await query.CountAsync();
            var users = await query
                .OrderByDescending(u => u.CreatedAt)
                .Skip((page - 1) * 20)
                .Take(20)
                .ToListAsync();

            ViewBag.Total = total;
            ViewBag.Page = page;
            ViewBag.Search = search;
            return View(users);
        }

        // POST: /Admin/BanUser
        [HttpPost]
        public async Task<IActionResult> BanUser(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user != null) { user.IsBanned = !user.IsBanned; await _db.SaveChangesAsync(); }
            return RedirectToAction("Users");
        }

        // POST: /Admin/DeleteUser
        [HttpPost]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user != null) { _db.Users.Remove(user); await _db.SaveChangesAsync(); }
            return RedirectToAction("Users");
        }

        // GET: /Admin/Visits
        public async Task<IActionResult> Visits(int page = 1)
        {
            var total = await _db.UserVisits.CountAsync();
            var visits = await _db.UserVisits
                .Include(v => v.User)
                .OrderByDescending(v => v.VisitedAt)
                .Skip((page - 1) * 50)
                .Take(50)
                .ToListAsync();

            ViewBag.Total = total;
            ViewBag.Page = page;
            return View(visits);
        }

        // GET: /Admin/SystemPrompts
        public async Task<IActionResult> SystemPrompts()
        {
            var prompts = await _db.SystemPrompts.OrderByDescending(p => p.CreatedAt).ToListAsync();
            return View(prompts);
        }

        // POST: /Admin/SavePrompt
        [HttpPost]
        public async Task<IActionResult> SavePrompt(SystemPrompt model)
        {
            if (model.IsDefault)
            {
                // Remove default from others
                var others = await _db.SystemPrompts.Where(p => p.IsDefault).ToListAsync();
                foreach (var p in others) p.IsDefault = false;
            }

            if (model.Id == 0)
            {
                model.CreatedAt = DateTime.UtcNow;
                model.UpdatedAt = DateTime.UtcNow;
                _db.SystemPrompts.Add(model);
            }
            else
            {
                var existing = await _db.SystemPrompts.FindAsync(model.Id);
                if (existing != null)
                {
                    existing.Name = model.Name;
                    existing.Content = model.Content;
                    existing.IsActive = model.IsActive;
                    existing.IsDefault = model.IsDefault;
                    existing.UpdatedAt = DateTime.UtcNow;
                }
            }

            await _db.SaveChangesAsync();
            TempData["Success"] = "Sistem promptu saxlanıldı.";
            return RedirectToAction("SystemPrompts");
        }

        // GET: /Admin/AiModels
        public async Task<IActionResult> AiModels()
        {
            var models = await _db.AiModels.OrderByDescending(m => m.CreatedAt).ToListAsync();
            return View(models);
        }

        // POST: /Admin/SaveModel
        [HttpPost]
        public async Task<IActionResult> SaveModel(AiModel model)
        {
            if (model.Id == 0) { model.CreatedAt = DateTime.UtcNow; _db.AiModels.Add(model); }
            else
            {
                var existing = await _db.AiModels.FindAsync(model.Id);
                if (existing != null)
                {
                    existing.Name = model.Name; existing.ApiName = model.ApiName;
                    existing.Description = model.Description; existing.IsActive = model.IsActive;
                    existing.IsDefault = model.IsDefault; existing.MaxTokens = model.MaxTokens;
                }
            }
            await _db.SaveChangesAsync();
            TempData["Success"] = "Model saxlanıldı.";
            return RedirectToAction("AiModels");
        }

        // GET: /Admin/Messages
        public async Task<IActionResult> Messages()
        {
            var messages = await _db.ContactMessages.OrderByDescending(m => m.CreatedAt).ToListAsync();
            return View(messages);
        }

        // POST: /Admin/UpdateUserLimit
        [HttpPost]
        public async Task<IActionResult> UpdateUserLimit(int userId, int limit)
        {
            var user = await _db.Users.FindAsync(userId);
            if (user != null) { user.DailyMessageLimit = limit; await _db.SaveChangesAsync(); }
            return Json(new { success = true });
        }
    }
}
