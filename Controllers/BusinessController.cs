using Bookify.Models;
using Bookify.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Bookify.Controllers
{
    [Authorize(Roles = "Business")]
    public class BusinessController : Controller
    {
        private readonly BookifyDbContext _context;

        public BusinessController(BookifyDbContext context)
        {
            _context = context;
        }

        // =====================================================
        // BUSINESS DETAILS PAGE (CUSTOMER VIEW)
        // =====================================================
        [AllowAnonymous]
        public IActionResult Details(int id)
        {
            var business = _context.Businesses
                .Include(b => b.Reviews)
                    .ThenInclude(r => r.User)

                .Include(b => b.Services)

                .FirstOrDefault(b => b.BusinessId == id);

            if (business == null)
                return NotFound();

            return View(business);
        }

        // =====================================================
        // GET SLOTS
        // =====================================================

        [AllowAnonymous]
        public IActionResult GetSlots(int businessId, DateOnly date)
        {
            // BLOCK PAST DATES
            if (date < DateOnly.FromDateTime(DateTime.Today))
            {
                return Json(new List<object>());
            }

            int day =
                (int)date.DayOfWeek;

            // CHECK BUSINESS OPEN
            bool isOpen =
                _context.BusinessHours.Any(h =>
                    h.BusinessId == businessId &&
                    h.DayOfWeek == day &&
                    h.IsOpen);

            if (!isOpen)
            {
                return Json(new List<object>());
            }

            var slots = _context.TimeSlots
                .Where(s =>
                    s.BusinessId == businessId &&
                    s.SlotDate == date &&
                    s.IsBooked == false)
                .OrderBy(s => s.SlotTime)
                .Select(s => new
                {
                    slotId = s.SlotId,

                    time = s.SlotTime.ToString("hh\\:mm")
                })
                .ToList();

            return Json(slots);
        }

        // =====================================================
        // GET AVAILABLE DATES
        // =====================================================
        [AllowAnonymous]
        [HttpGet]
        public IActionResult GetAvailableDates(int businessId)
        {
            var businessHours = _context.BusinessHours
                .Where(h =>
                    h.BusinessId == businessId &&
                    h.IsOpen == true)
                .ToList();

            var result = new List<object>();

            for (int i = 0; i < 30; i++)
            {
                var date = DateOnly.FromDateTime(DateTime.Today.AddDays(i));

                int day = (int)date.DayOfWeek;

                bool isOpen =
                    businessHours.Any(h => h.DayOfWeek == day);

                result.Add(new
                {
                    date = date.ToString("yyyy-MM-dd"),
                    hasSlots = isOpen
                });
            }

            return Json(result);
        }

        // =====================================================
        // BUSINESS DASHBOARD
        // =====================================================
        public IActionResult Dashboard()
        {
            int businessId = GetBusinessId();

            var appointments = _context.Appointments
                .Include(a => a.User)
                .Include(a => a.Service)
                .Where(a => a.BusinessId == businessId)
                .OrderByDescending(a => a.CreatedAt)
                .ToList();

            var business = _context.Businesses
                .FirstOrDefault(b => b.BusinessId == businessId);

            ViewBag.Business = business;

            return View(appointments);
        }

        // =====================================================
        // COMPLETE APPOINTMENT
        // =====================================================
        [HttpPost]
        public IActionResult Complete(int id)
        {
            int businessId = GetBusinessId();

            var appointment = _context.Appointments
                .FirstOrDefault(a =>
                    a.AppointmentId == id &&
                    a.BusinessId == businessId);

            if (appointment == null)
                return NotFound();

            appointment.Status = "Completed";

            // Notify customer
            _context.Notifications.Add(new Notification
            {
                UserId = appointment.UserId,

                Message = "Your appointment has been completed.",

                CreatedAt = DateTime.Now,

                IsRead = false
            });

            _context.SaveChanges();

            return RedirectToAction("Dashboard");
        }

        // =====================================================
        // CANCEL APPOINTMENT
        // =====================================================
        [HttpPost]
        public IActionResult CancelAppointment(int id)
        {
            int businessId = GetBusinessId();

            var appointment = _context.Appointments
                .FirstOrDefault(a =>
                    a.AppointmentId == id &&
                    a.BusinessId == businessId);

            if (appointment == null)
                return NotFound();

            appointment.Status = "Cancelled";

            // Free slot again
            var slot = _context.TimeSlots
                .FirstOrDefault(s => s.SlotId == appointment.SlotId);

            if (slot != null)
                slot.IsBooked = false;

            // Notify customer
            _context.Notifications.Add(new Notification
            {
                UserId = appointment.UserId,

                Message = "Your appointment was cancelled by the business.",

                CreatedAt = DateTime.Now,

                IsRead = false
            });

            _context.SaveChanges();

            return RedirectToAction("Dashboard");
        }

        // =====================================================
        // ALL APPOINTMENTS
        // =====================================================
        public IActionResult Appointments()
        {
            int businessId = GetBusinessId();

            var appointments = _context.Appointments
                .Include(a => a.User)
                .Where(a => a.BusinessId == businessId)
                .OrderByDescending(a => a.AppointmentDate)
                .ToList();

            return View(appointments);
        }

        // =====================================================
        // CUSTOMER DETAILS
        // =====================================================
        public IActionResult CustomerDetails(int id)
        {
            int businessId = GetBusinessId();

            var customer = _context.Users
                .FirstOrDefault(u => u.UserId == id);

            if (customer == null)
                return NotFound();

            var appointments = _context.Appointments
                .Where(a =>
                    a.UserId == id &&
                    a.BusinessId == businessId)
                .OrderByDescending(a => a.AppointmentDate)
                .ToList();

            ViewBag.Appointments = appointments;

            return View(customer);
        }

        // =====================================================
        // BOOK FOR CUSTOMER PAGE
        // =====================================================
        public IActionResult BookForCustomer()
        {
            int businessId = GetBusinessId();

            var customers = _context.Users.ToList();

            var slots = _context.TimeSlots
                .Where(t =>
                    t.BusinessId == businessId &&
                    t.IsBooked == false)
                .ToList();

            ViewBag.Customers = customers;
            ViewBag.Slots = slots;

            return View();
        }

        // =====================================================
        // BOOK FOR CUSTOMER POST
        // =====================================================
        [HttpPost]
        public IActionResult BookForCustomer(BusinessBookAppointmentViewModel model)
        {
            int businessId = GetBusinessId();

            var slot = _context.TimeSlots
                .FirstOrDefault(s =>
                    s.SlotId == model.SelectedSlotId &&
                    s.BusinessId == businessId);

            if (slot == null || slot.IsBooked == true)
            {
                ViewBag.Error = "Slot not available.";
                return View();
            }

            var appointment = new Appointment
            {
                UserId = model.SelectedUserId,

                BusinessId = businessId,

                SlotId = slot.SlotId,

                AppointmentDate = slot.SlotDate,

                AppointmentTime = slot.SlotTime,

                Status = "Booked",

                CreatedAt = DateTime.Now
            };

            slot.IsBooked = true;

            _context.Appointments.Add(appointment);

            // Notify customer
            _context.Notifications.Add(new Notification
            {
                UserId = model.SelectedUserId,

                Message = "A business booked an appointment for you.",

                CreatedAt = DateTime.Now,

                IsRead = false
            });

            _context.SaveChanges();

            return RedirectToAction("Dashboard");
        }

        // =====================================================
        // MANAGE SLOTS
        // =====================================================
        public IActionResult ManageSlots()
        {
            int businessId = GetBusinessId();

            var slots = _context.TimeSlots
                .Where(s => s.BusinessId == businessId)
                .OrderBy(s => s.SlotDate)
                .ThenBy(s => s.SlotTime)
                .ToList();

            return View(slots);
        }

        // =====================================================
        // CREATE SLOT
        // =====================================================
        public IActionResult CreateSlot()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateSlot(DateOnly date, TimeOnly time)
        {
            int businessId = GetBusinessId();

            bool exists = _context.TimeSlots.Any(s =>
                s.BusinessId == businessId &&
                s.SlotDate == date &&
                s.SlotTime == time);

            if (exists)
            {
                ViewBag.Error = "Slot already exists.";
                return View();
            }

            _context.TimeSlots.Add(new TimeSlot
            {
                BusinessId = businessId,
                SlotDate = date,
                SlotTime = time,
                IsBooked = false
            });

            _context.SaveChanges();

            return RedirectToAction("ManageSlots");
        }

        // =====================================================
        // DELETE SLOT
        // =====================================================
        [HttpPost]
        public IActionResult DeleteSlot(int id)
        {
            int businessId = GetBusinessId();

            var slot = _context.TimeSlots
                .FirstOrDefault(s =>
                    s.SlotId == id &&
                    s.BusinessId == businessId);

            if (slot != null && slot.IsBooked != true)
            {
                _context.TimeSlots.Remove(slot);
                _context.SaveChanges();
            }

            return RedirectToAction("ManageSlots");
        }

        // =====================================================
        // GENERATE SLOTS PAGE
        // =====================================================
        public IActionResult GenerateSlots()
        {
            return View();
        }

        // =====================================================
        // GENERATE SLOTS POST
        // =====================================================
        private void GenerateSlotsForBusiness(int businessId)
        {
            var hours = _context.BusinessHours
                .Where(h => h.BusinessId == businessId && h.IsOpen)
                .ToList();

            for (int i = 0; i < 14; i++)
            {
                var date = DateOnly.FromDateTime(DateTime.Today.AddDays(i));

                int day = (int)date.DayOfWeek;

                var schedule = hours
                    .FirstOrDefault(h => h.DayOfWeek == day);

                if (schedule == null)
                    continue;

                TimeOnly current =
                    schedule.StartTime;

                while (current < schedule.EndTime)
                {
                    bool exists = _context.TimeSlots.Any(s =>
                        s.BusinessId == businessId &&
                        s.SlotDate == date &&
                        s.SlotTime == current);

                    if (!exists)
                    {
                        _context.TimeSlots.Add(new TimeSlot
                        {
                            BusinessId = businessId,
                            SlotDate = date,
                            SlotTime = current,
                            IsBooked = false
                        });
                    }

                    current = current.AddMinutes(60);
                }
            }

            _context.SaveChanges();
        }

        // =====================================================
        // ANALYTICS
        // =====================================================
        public IActionResult Analytics()
        {
            int businessId = GetBusinessId();

            var appointments = _context.Appointments
                .Include(a => a.User)
                .Where(a => a.BusinessId == businessId)
                .ToList();

            var business = _context.Businesses
                .FirstOrDefault(b => b.BusinessId == businessId);

            int totalAppointments = appointments.Count;

            int completed =
                appointments.Count(a => a.Status == "Completed");

            int cancelled =
                appointments.Count(a => a.Status == "Cancelled");

            int totalCustomers =
                appointments.Select(a => a.UserId)
                    .Distinct()
                    .Count();

            decimal revenue = appointments
                .Where(a => a.Status == "Completed")
                .Sum(a => a.Price ?? 0);

            var mostBookedDay = appointments
                .GroupBy(a => a.AppointmentDate.DayOfWeek)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key.ToString())
                .FirstOrDefault();

            ViewBag.TotalAppointments = totalAppointments;
            ViewBag.Completed = completed;
            ViewBag.Cancelled = cancelled;
            ViewBag.TotalCustomers = totalCustomers;
            ViewBag.Revenue = revenue;
            ViewBag.MostBookedDay = mostBookedDay;

            return View();
        }

        // =====================================================
        // GET WORKING HOURS
        // =====================================================

        public IActionResult SetHours()
        {
            int businessId = GetBusinessId();

            var hours = _context.BusinessHours
                .Where(h => h.BusinessId == businessId)
                .ToList();

            return View(hours);
        }

        // =====================================================
        // SAVE WORKING HOURS
        // =====================================================

        [HttpPost]
        public IActionResult SetHours(List<BusinessHour> hours)
        {
            int businessId = GetBusinessId();

            var existing = _context.BusinessHours
                .Where(h => h.BusinessId == businessId);

            _context.BusinessHours.RemoveRange(existing);

            foreach (var h in hours)
            {
                h.BusinessId = businessId;

                _context.BusinessHours.Add(h);
            }

            _context.SaveChanges();

            return RedirectToAction("Dashboard");
        }

        // =====================================================
        // GENERATE WEEKLY SLOTS
        // =====================================================
        public IActionResult GenerateWeeklySlots(
            int days = 7,
            int intervalMinutes = 30)
        {
            int businessId = GetBusinessId();

            var hours = _context.BusinessHours
                .Where(h => h.BusinessId == businessId)
                .ToList();

            var today = DateTime.Today;

            for (int i = 0; i < days; i++)
            {
                var date = today.AddDays(i);

                int dayOfWeek = (int)date.DayOfWeek;

                var dayHours = hours
                    .FirstOrDefault(h =>
                        h.DayOfWeek == dayOfWeek);

                if (dayHours == null)
                    continue;

                var currentTime = dayHours.StartTime;

                while (currentTime < dayHours.EndTime)
                {
                    var slotDate =
                        DateOnly.FromDateTime(date);

                    bool exists = _context.TimeSlots.Any(s =>
                        s.BusinessId == businessId &&
                        s.SlotDate == slotDate &&
                        s.SlotTime == currentTime);

                    if (!exists)
                    {
                        _context.TimeSlots.Add(new TimeSlot
                        {
                            BusinessId = businessId,
                            SlotDate = slotDate,
                            SlotTime = currentTime,
                            IsBooked = false
                        });
                    }

                    currentTime =
                        currentTime.AddMinutes(intervalMinutes);
                }
            }

            _context.SaveChanges();

            return RedirectToAction("ManageSlots");
        }

        // =====================================================
        // GET AVAILABLE DAYS
        // =====================================================

        [AllowAnonymous]
        public IActionResult GetAvailableDays(int businessId)
        {
            var days = _context.BusinessHours
                .Where(h =>
                    h.BusinessId == businessId &&
                    h.IsOpen)
                .Select(h => h.DayOfWeek)
                .ToList();

            return Json(days);
        }

        // =====================================================
        // PRIVATE HELPERS
        // =====================================================

        private int GetBusinessId()
        {
            return int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier).Value);
        }
    }
}