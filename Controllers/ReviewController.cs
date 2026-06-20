using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bookify.Models;
using System.Security.Claims;

namespace Bookify.Controllers
{
    [Authorize(Roles = "Customer")]
    public class ReviewController : Controller
    {
        private readonly BookifyDbContext _context;

        public ReviewController(BookifyDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult AddReview(int businessId, int rating, string comment)
        {
            var userId =
                int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            // Prevent duplicate reviews
            var exists = _context.Reviews
                .Any(r => r.UserId == userId &&
                          r.BusinessId == businessId);

            if (exists)
            {
                return RedirectToAction(
                    "Details",
                    "Business",
                    new { id = businessId });
            }

            // Create review
            var review = new Review
            {
                BusinessId = businessId,
                UserId = userId,
                Rating = rating,
                Comment = comment,
                CreatedAt = DateTime.Now
            };

            _context.Reviews.Add(review);

            // =========================================
            // CREATE NOTIFICATION
            // =========================================
            _context.Notifications.Add(new Notification
            {
                BusinessId = businessId,
                Message = "A new review was added to your business.",
                CreatedAt = DateTime.Now,
                IsRead = false
            });

            _context.SaveChanges();

            return RedirectToAction(
                "Details",
                "Business",
                new { id = businessId });
        }
    }
}