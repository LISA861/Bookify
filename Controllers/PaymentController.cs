using Bookify.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Bookify.Controllers
{
    [Authorize(Roles = "Customer")]
    public class PaymentController : Controller
    {
        private readonly BookifyDbContext _context;

        public PaymentController(BookifyDbContext context)
        {
            _context = context;
        }

        // =====================================================
        // INITIALIZE PAYMENT
        // =====================================================

        [HttpPost]
        public IActionResult InitializePayment(
            int slotId,
            int serviceId,
            int businessId)
        {
            var slot = _context.TimeSlots
                .FirstOrDefault(s => s.SlotId == slotId);

            var service = _context.Services
                .FirstOrDefault(s => s.ServiceId == serviceId);

            var business = _context.Businesses
                .FirstOrDefault(b => b.BusinessId == businessId);

            if (slot == null || service == null || business == null)
                return NotFound();

            if (slot.IsBooked == true)
            {
                TempData["Error"] = "This slot has already been booked.";

                return RedirectToAction(
                    "Details",
                    "Business",
                    new { id = businessId });
            }

            // =====================================================
            // GENERATE MOCK PAYMENT REFERENCE
            // (Replace this section with Paystack/Stripe later)
            // =====================================================

            string paymentReference =
                "BKF-" + Guid.NewGuid().ToString("N").ToUpper()[..12];

            // STORE IN TEMPDATA FOR VERIFICATION STEP
            TempData["PaymentReference"] = paymentReference;
            TempData["SlotId"] = slotId;
            TempData["ServiceId"] = serviceId;
            TempData["BusinessId"] = businessId;
            TempData["Amount"] = service.Price.ToString("F2");
            TempData["ServiceName"] = service.Name;
            TempData["BusinessName"] = business.Name;

            return RedirectToAction("VerifyPayment");
        }

        // =====================================================
        // VERIFY PAYMENT
        // =====================================================

        [HttpGet]
        public IActionResult VerifyPayment()
        {
            string? reference = TempData["PaymentReference"] as string;
            string? slotIdRaw = TempData["SlotId"]?.ToString();
            string? serviceIdRaw = TempData["ServiceId"]?.ToString();
            string? businessIdRaw = TempData["BusinessId"]?.ToString();
            string? amount = TempData["Amount"] as string;
            string? serviceName = TempData["ServiceName"] as string;
            string? businessName = TempData["BusinessName"] as string;

            if (reference == null ||
                slotIdRaw == null ||
                serviceIdRaw == null ||
                businessIdRaw == null)
            {
                TempData["Error"] = "Payment session expired. Please try again.";
                return RedirectToAction("Index", "Home");
            }

            int slotId = int.Parse(slotIdRaw);
            int serviceId = int.Parse(serviceIdRaw);
            int businessId = int.Parse(businessIdRaw);

            var slot = _context.TimeSlots
                .FirstOrDefault(s => s.SlotId == slotId);

            if (slot == null || slot.IsBooked == true)
            {
                TempData["Error"] = "This slot is no longer available.";
                return RedirectToAction("Details", "Business", new { id = businessId });
            }

            ViewBag.Reference = reference;
            ViewBag.SlotId = slotId;
            ViewBag.ServiceId = serviceId;
            ViewBag.BusinessId = businessId;
            ViewBag.Amount = amount;
            ViewBag.ServiceName = serviceName;
            ViewBag.BusinessName = businessName;

            // Use the slot's own date/time directly instead of round-tripping
            // through TempData strings — avoids any TempData serialization quirks
            ViewBag.SlotDate = slot.SlotDate.ToString("yyyy-MM-dd");
            ViewBag.SlotTime = slot.SlotTime.ToString("hh\\:mm");

            return View();
        }
        // =====================================================
        // CONFIRM PAYMENT POST
        // (Simulates successful payment and creates booking)
        // =====================================================

        [HttpPost]
        public IActionResult ConfirmPayment(
            int slotId,
            int serviceId,
            int businessId,
            string paymentReference)
        {
            int userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var slot = _context.TimeSlots
                .FirstOrDefault(s => s.SlotId == slotId);

            var service = _context.Services
                .FirstOrDefault(s => s.ServiceId == serviceId);

            if (slot == null || service == null || slot.IsBooked == true)
            {
                TempData["Error"] = "Booking failed. Slot is no longer available.";

                return RedirectToAction(
                    "Details",
                    "Business",
                    new { id = businessId });
            }

            // =====================================================
            // CREATE APPOINTMENT
            // =====================================================

            var appointment = new Appointment
            {
                UserId = userId,
                BusinessId = businessId,
                ServiceId = serviceId,
                SlotId = slotId,
                AppointmentDate = slot.SlotDate,
                AppointmentTime = slot.SlotTime,
                Price = service.Price,
                Status = "Booked",
                CreatedAt = DateTime.Now
            };

            slot.IsBooked = true;

            _context.Appointments.Add(appointment);
            _context.SaveChanges();

            // =====================================================
            // RECORD PAYMENT
            // =====================================================

            var payment = new Payment
            {
                AppointmentId = appointment.AppointmentId,
                PaymentReference = paymentReference,
                PaymentStatus = "Success",
                Amount = service.Price,
                CreatedAt = DateTime.Now
            };

            _context.Payments.Add(payment);

            // =====================================================
            // NOTIFY BUSINESS
            // =====================================================

            _context.Notifications.Add(new Notification
            {
                BusinessId = businessId,
                Message = $"Payment received for {service.Name}. New appointment booked.",
                CreatedAt = DateTime.Now,
                IsRead = false
            });

            // =====================================================
            // NOTIFY CUSTOMER
            // =====================================================

            _context.Notifications.Add(new Notification
            {
                UserId = userId,
                Message = $"<i class=\"bi bi-check-circle-fill\"></i> Your payment for {service.Name} was successful. Appointment confirmed.",
                CreatedAt = DateTime.Now,
                IsRead = false
            });

            _context.SaveChanges();

            return RedirectToAction("Success", new { appointmentId = appointment.AppointmentId });
        }

        // =====================================================
        // SUCCESS PAGE
        // =====================================================

        public IActionResult Success(int appointmentId)
        {
            int userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var appointment = _context.Appointments
                .FirstOrDefault(a =>
                    a.AppointmentId == appointmentId &&
                    a.UserId == userId);

            if (appointment == null)
                return RedirectToAction("Index", "Home");

            var service = _context.Services
                .FirstOrDefault(s => s.ServiceId == appointment.ServiceId);

            var business = _context.Businesses
                .FirstOrDefault(b => b.BusinessId == appointment.BusinessId);

            var payment = _context.Payments
                .FirstOrDefault(p => p.AppointmentId == appointmentId);

            ViewBag.Appointment = appointment;
            ViewBag.Service = service;
            ViewBag.Business = business;
            ViewBag.Payment = payment;

            return View();
        }
    }
}