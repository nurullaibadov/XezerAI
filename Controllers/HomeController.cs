using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using XezerAI.Data;
using XezerAI.Models;
using XezerAI.Services;

namespace XezerAI.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        private readonly VisitorService _visitorService;

        public HomeController(AppDbContext db, VisitorService visitorService)
        {
            _db = db;
            _visitorService = visitorService;
        }

        public async Task<IActionResult> Index()
        {
            await _visitorService.LogVisitAsync(HttpContext);
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactMessage model)
        {
            if (ModelState.IsValid)
            {
                model.CreatedAt = DateTime.UtcNow;
                _db.ContactMessages.Add(model);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Mesajınız göndərildi!";
            }
            return RedirectToAction("Index");
        }
    }
}
