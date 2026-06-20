using Bookify.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Bookify.Controllers
{
    [Authorize(Roles = "Customer")]
    public class AppointmentController : Controller
    {
        private readonly BookifyDbContext _context;

        public AppointmentController(BookifyDbContext context)
        {
            _context = context;
        }

        // =========================================
        // BOOK PAGE
        // =========================================
        public IActionResult Book(int slotId)
        {
            var slot = _context.TimeSlots
                .Include(s => s.Business)
                .FirstOrDefault(s => s.SlotId == slotId);

            if (slot == null || slot.IsBooked == true)
                return NotFound();

            // LOAD SERVICES FOR BUSINESS
            var services = _context.Services
                .Where(s => s.BusinessId == slot.BusinessId)
                .ToList();

            ViewBag.Services = services;

            return View(slot);
        }

        // =========================================
        // DIRECT BOOKING
        // =========================================
        [HttpPost]
        public IActionResult BookConfirmed(int slotId, int serviceId)
        {
            var userId = GetLoggedInUserId();

            if (userId == 0)
                return RedirectToAction("Login", "Account");

            var slot = _context.TimeSlots
                .FirstOrDefault(s => s.SlotId == slotId);

            if (slot == null || slot.IsBooked == true)
                return BadRequest("Slot already booked.");

            CreateAppointment(userId, slot, serviceId);

            return RedirectToAction("Success");
        }

        // =========================================
        // MY APPOINTMENTS
        // =========================================
        public IActionResult MyAppointments()
        {
            int userId = GetLoggedInUserId();

            var appointments = _context.Appointments
                .Include(a => a.Business)
                .Include(a => a.Service)
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.CreatedAt)
                .ToList();

            return View(appointments);
        }

        // =========================================
        // CANCEL APPOINTMENT
        // =========================================
        [HttpPost]
        public IActionResult Cancel(int id)
        {
            int userId = GetLoggedInUserId();

            var appointment = _context.Appointments
                .FirstOrDefault(a =>
                    a.AppointmentId == id &&
                    a.UserId == userId);

            if (appointment == null)
                return NotFound();

            appointment.Status = "Cancelled";

            // FREE SLOT AGAIN
            var slot = _context.TimeSlots
                .FirstOrDefault(s => s.SlotId == appointment.SlotId);

            if (slot != null)
                slot.IsBooked = false;

            // NOTIFY BUSINESS
            _context.Notifications.Add(new Notification
            {
                BusinessId = appointment.BusinessId,

                Message = "A customer cancelled an appointment.",

                CreatedAt = DateTime.Now,

                IsRead = false
            });

            _context.SaveChanges();

            return RedirectToAction("MyAppointments");
        }

        // =========================================
        // PAYMENT PAGE
        // =========================================
        public IActionResult Payment(
            int slotId,
            int businessId,
            int serviceId)
        {
            var slot = _context.TimeSlots
                .FirstOrDefault(s => s.SlotId == slotId);

            var business = _context.Businesses
                .FirstOrDefault(b => b.BusinessId == businessId);

            var service = _context.Services
                .FirstOrDefault(s => s.ServiceId == serviceId);

            if (slot == null || business == null || service == null)
                return NotFound();

            ViewBag.Slot = slot;
            ViewBag.Business = business;
            ViewBag.Service = service;
            ViewBag.Amount = service.Price;

            return View();
        }

        // =========================================
        // CONFIRM PAYMENT
        // =========================================
        [HttpPost]
        public IActionResult ConfirmPayment(
            int slotId,
            int businessId,
            int serviceId)
        {
            int userId = GetLoggedInUserId();

            var slot = _context.TimeSlots
                .FirstOrDefault(s => s.SlotId == slotId);

            if (slot == null || slot.IsBooked == true)
                return RedirectToAction("Index", "Home");

            CreateAppointment(userId, slot, serviceId);

            return RedirectToAction("Success");
        }

        // =========================================
        // SUCCESS PAGE
        // =========================================
        public IActionResult Success()
        {
            return View();
        }

        // =========================================
        // PRIVATE HELPER METHODS
        // =========================================

        private int GetLoggedInUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null)
                return 0;

            return int.Parse(claim.Value);
        }

        private void CreateAppointment(
            int userId,
            TimeSlot slot,
            int serviceId)
        {
            var service = _context.Services
                .FirstOrDefault(s => s.ServiceId == serviceId);

            if (service == null)
                return;

            var appointment = new Appointment
            {
                UserId = userId,

                BusinessId = slot.BusinessId,

                ServiceId = serviceId,

                SlotId = slot.SlotId,

                AppointmentDate = slot.SlotDate,

                AppointmentTime = slot.SlotTime,

                Price = service.Price,

                Status = "Booked",

                CreatedAt = DateTime.Now
            };

            // MARK SLOT AS BOOKED
            slot.IsBooked = true;

            _context.Appointments.Add(appointment);

            // NOTIFY BUSINESS
            _context.Notifications.Add(new Notification
            {
                BusinessId = slot.BusinessId,

                Message = $"New appointment booked for {service.Name}.",

                CreatedAt = DateTime.Now,

                IsRead = false
            });

            _context.SaveChanges();
        }
    }
}