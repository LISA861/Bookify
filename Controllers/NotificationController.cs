using Bookify.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Bookify.Controllers
{
    [Authorize]
    public class NotificationController : Controller
    {
        private readonly BookifyDbContext _context;

        public NotificationController(BookifyDbContext context)
        {
            _context = context;
        }

        // ================= LIST NOTIFICATIONS =================
        public IActionResult Index()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return RedirectToAction("Login", "Account");

            int id = int.Parse(userIdClaim.Value);

            IQueryable<Notification> query;

            if (User.IsInRole("Business"))
            {
                query = _context.Notifications
                    .Where(n => n.BusinessId == id);
            }
            else
            {
                query = _context.Notifications
                    .Where(n => n.UserId == id);
            }

            var notifications = query
                .OrderByDescending(n => n.CreatedAt)
                .ToList();

            return View(notifications);
        }

        // ================= MARK AS READ =================
        [HttpPost]
        public IActionResult MarkAsRead(int id)
        {
            var notification = _context.Notifications
                .FirstOrDefault(n => n.Id == id);

            if (notification != null)
            {
                notification.IsRead = true;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // ================= MARK ALL AS READ =================
        [HttpPost]
        public IActionResult MarkAllAsRead()
        {
            int id = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            IQueryable<Notification> query;

            if (User.IsInRole("Business"))
                query = _context.Notifications
                    .Where(n => n.BusinessId == id && n.IsRead == false);
            else
                query = _context.Notifications
                    .Where(n => n.UserId == id && n.IsRead == false);

            var notifications = query.ToList();

            foreach (var n in notifications)
            {
                n.IsRead = true;
            }

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // ================= DELETE NOTIFICATION =================
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var notification = _context.Notifications
                .FirstOrDefault(n => n.Id == id);

            if (notification != null)
            {
                _context.Notifications.Remove(notification);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}