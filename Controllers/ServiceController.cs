using Bookify.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Bookify.Controllers
{
    [Authorize(Roles = "Business")]
    public class ServiceController : Controller
    {
        private readonly BookifyDbContext _context;

        public ServiceController(BookifyDbContext context)
        {
            _context = context;
        }

        // =====================================================
        // SERVICE LIST
        // =====================================================
        public IActionResult Index()
        {
            int businessId = GetBusinessId();

            var services = _context.Services
                .Where(s => s.BusinessId == businessId)
                .OrderByDescending(s => s.CreatedAt)
                .ToList();

            return View(services);
        }

        // =====================================================
        // CREATE SERVICE
        // =====================================================
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Service model)
        {
            int businessId = GetBusinessId();

            model.BusinessId = businessId;
            model.CreatedAt = DateTime.Now;
            model.IsActive = true;

            _context.Services.Add(model);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // =====================================================
        // EDIT SERVICE
        // =====================================================
        public IActionResult Edit(int id)
        {
            int businessId = GetBusinessId();

            var service = _context.Services
                .FirstOrDefault(s =>
                    s.ServiceId == id &&
                    s.BusinessId == businessId);

            if (service == null)
                return NotFound();

            return View(service);
        }

        [HttpPost]
        public IActionResult Edit(Service model)
        {
            int businessId = GetBusinessId();

            var service = _context.Services
                .FirstOrDefault(s =>
                    s.ServiceId == model.ServiceId &&
                    s.BusinessId == businessId);

            if (service == null)
                return NotFound();

            service.Name = model.Name;
            service.Description = model.Description;
            service.Price = model.Price;
            service.DurationMinutes = model.DurationMinutes;
            service.IsActive = model.IsActive;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // =====================================================
        // DELETE
        // =====================================================
        [HttpPost]
        public IActionResult Delete(int id)
        {
            int businessId = GetBusinessId();

            var service = _context.Services
                .FirstOrDefault(s =>
                    s.ServiceId == id &&
                    s.BusinessId == businessId);

            if (service == null)
                return NotFound();

            _context.Services.Remove(service);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // =====================================================
        // HELPER
        // =====================================================
        private int GetBusinessId()
        {
            return int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }
    }
}