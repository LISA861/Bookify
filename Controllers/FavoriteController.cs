using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bookify.Models;
using System.Security.Claims;

namespace Bookify.Controllers
{
    [Authorize(Roles = "Customer")]
    public class FavoriteController : Controller
    {
        private readonly BookifyDbContext _context;

        public FavoriteController(BookifyDbContext context)
        {
            _context = context;
        }

        // ADD FAVORITE
        public IActionResult Add(int businessId)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            bool exists = _context.Favorites.Any(f =>
                f.UserId == userId && f.BusinessId == businessId);

            if (!exists)
            {
                var fav = new Favorite
                {
                    UserId = userId,
                    BusinessId = businessId
                };

                _context.Favorites.Add(fav);
                _context.SaveChanges();
            }

            return RedirectToAction("Index", "Home");
        }

        // REMOVE FAVORITE
        public IActionResult Remove(int businessId)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var fav = _context.Favorites
                .FirstOrDefault(f => f.UserId == userId && f.BusinessId == businessId);

            if (fav != null)
            {
                _context.Favorites.Remove(fav);
                _context.SaveChanges();
            }

            return RedirectToAction("Index", "Home");
        }

        // VIEW FAVORITES
        public IActionResult MyFavorites()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var favorites = _context.Favorites
                .Where(f => f.UserId == userId)
                .Select(f => f.Business)
                .ToList();

            return View(favorites);
        }
    }
}