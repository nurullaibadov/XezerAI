using XezerAI.Data;
using XezerAI.Models;

namespace XezerAI.Services
{
    public class VisitorService
    {
        private readonly AppDbContext _db;

        public VisitorService(AppDbContext db)
        {
            _db = db;
        }

        public async Task LogVisitAsync(HttpContext context, int? userId = null)
        {
            var ip = context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            var userAgent = context.Request.Headers["User-Agent"].ToString();
            var page = context.Request.Path.ToString();
            var referrer = context.Request.Headers["Referer"].ToString();

            var isBot = userAgent.ToLower().Contains("bot") ||
                        userAgent.ToLower().Contains("crawler") ||
                        userAgent.ToLower().Contains("spider");

            var visit = new UserVisit
            {
                UserId = userId,
                IpAddress = ip,
                UserAgent = userAgent,
                Page = page,
                Referrer = referrer,
                IsBot = isBot,
                VisitedAt = DateTime.UtcNow
            };

            _db.UserVisits.Add(visit);
            await _db.SaveChangesAsync();
        }
    }
}
