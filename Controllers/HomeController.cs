using Bookify.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Bookify.Controllers
{
    public class HomeController : Controller
    {
        private readonly BookifyDbContext _context;

        public HomeController(BookifyDbContext context)
        {
            _context = context;
        }

        // =====================================================
        // HOME PAGE
        // =====================================================
        [AllowAnonymous]
        public IActionResult Index(
            string search,
            int? categoryId,
            string location,
            string sort)
        {
            // ================= FAVORITES (CUSTOMERS ONLY) =================
            if (User.Identity != null &&
                User.Identity.IsAuthenticated &&
                User.IsInRole("Customer"))
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

                ViewBag.Favorites = _context.Favorites
                    .Where(f => f.UserId == userId)
                    .Select(f => f.BusinessId)
                    .ToList();
            }
            else
            {
                ViewBag.Favorites = new List<int>();
            }

            // ================= CATEGORIES =================
            ViewBag.Categories = _context.Categories
                .OrderBy(c => c.Name)
                .ToList();

            // =====================================================
            // BASE QUERY — only load what's needed
            // =====================================================
            var query = _context.Businesses
                .Where(b => b.IsPublic == true && b.ProfileCompleted == true && b.IsApproved == true)
                .Include(b => b.Category)
                .AsQueryable();

            // SEARCH
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(b => b.Name.Contains(search) ||
                                          (b.Description != null && b.Description.Contains(search)));
            }

            // CATEGORY FILTER
            if (categoryId.HasValue)
                query = query.Where(b => b.CategoryId == categoryId);

            // LOCATION FILTER
            if (!string.IsNullOrWhiteSpace(location))
            {
                location = location.Trim();
                query = query.Where(b => b.Location != null && b.Location.Contains(location));
            }

            // =====================================================
            // PROJECT TO LIGHTWEIGHT RESULT FIRST (avoids loading full Reviews/Slots collections)
            // =====================================================
            var businessList = query
                .Select(b => new
                {
                    Business = b,
                    AvgRating = b.Reviews.Any() ? b.Reviews.Average(r => r.Rating ?? 0) : 0,
                    ReviewCount = b.Reviews.Count(),
                    MinPrice = b.Services.Any() ? b.Services.Min(s => s.Price) : b.PricePerSlot,
                    MaxPrice = b.Services.Any() ? b.Services.Max(s => s.Price) : b.PricePerSlot,
                    AvailableSlots = b.TimeSlots.Count(s => s.IsBooked != true)
                })
                .ToList();

            // SORT OR RANDOMIZE (now sorting small in-memory data, not full entities)
            businessList = string.IsNullOrEmpty(sort)
                ? businessList.OrderBy(x => Guid.NewGuid()).ToList()
                : sort switch
                {
                    "rating" => businessList.OrderByDescending(x => x.AvgRating).ToList(),
                    "popular" => businessList.OrderByDescending(x => x.ReviewCount).ToList(),
                    "lowprice" => businessList.OrderBy(x => x.MinPrice).ToList(),
                    "highprice" => businessList.OrderByDescending(x => x.MaxPrice).ToList(),
                    "availability" => businessList.OrderByDescending(x => x.AvailableSlots).ToList(),
                    _ => businessList.OrderBy(x => Guid.NewGuid()).ToList()
                };

            var finalList = businessList.Select(x => x.Business).ToList();

            // =====================================================
            // TRENDING — let SQL do the aggregation, only take 5
            // =====================================================
            ViewBag.TrendingBusinesses = _context.Businesses
                .Where(b => b.IsPublic == true && b.ProfileCompleted == true)
                .OrderByDescending(b => b.Reviews.Count())
                .Take(5)
                .ToList();

            // =====================================================
            // TOP RATED
            // =====================================================
            ViewBag.TopRatedBusinesses = _context.Businesses
                .Where(b => b.IsPublic == true && b.ProfileCompleted == true)
                .OrderByDescending(b => b.Reviews.Any() ? b.Reviews.Average(r => r.Rating ?? 0) : 0)
                .Take(5)
                .ToList();

            return View(finalList);
        }
    }
}