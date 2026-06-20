using Bookify.Models;

namespace Bookify.Services
{
    public class NotificationService
    {
        private readonly BookifyDbContext _context;

        public NotificationService(BookifyDbContext context)
        {
            _context = context;
        }

        // =====================================================
        // NOTIFY BUSINESS
        // =====================================================
        public void NotifyBusiness(int businessId, string message)
        {
            _context.Notifications.Add(new Notification
            {
                BusinessId = businessId,
                Message = message,
                IsRead = false,
                CreatedAt = DateTime.Now
            });

            _context.SaveChanges();
        }

        // =====================================================
        // NOTIFY CUSTOMER
        // =====================================================
        public void NotifyCustomer(int userId, string message)
        {
            _context.Notifications.Add(new Notification
            {
                UserId = userId,
                Message = message,
                IsRead = false,
                CreatedAt = DateTime.Now
            });

            _context.SaveChanges();
        }

        // =====================================================
        // NOTIFY BOTH PARTIES
        // =====================================================
        public void NotifyBoth(
            int userId,
            int businessId,
            string customerMessage,
            string businessMessage)
        {
            _context.Notifications.AddRange(
                new Notification
                {
                    UserId = userId,
                    Message = customerMessage,
                    IsRead = false,
                    CreatedAt = DateTime.Now
                },
                new Notification
                {
                    BusinessId = businessId,
                    Message = businessMessage,
                    IsRead = false,
                    CreatedAt = DateTime.Now
                }
            );

            _context.SaveChanges();
        }

        // =====================================================
        // APPOINTMENT BOOKED
        // =====================================================
        public void AppointmentBooked(
            int userId,
            int businessId,
            string serviceName)
        {
            NotifyBoth(
                userId,
                businessId,
                customerMessage: $"Your appointment for {serviceName} has been confirmed.",
                businessMessage: $"New appointment booked for {serviceName}."
            );
        }

        // =====================================================
        // APPOINTMENT CANCELLED BY CUSTOMER
        // =====================================================
        public void AppointmentCancelledByCustomer(
            int userId,
            int businessId)
        {
            NotifyBusiness(
                businessId,
                "A customer cancelled their appointment.");
        }

        // =====================================================
        // APPOINTMENT CANCELLED BY BUSINESS
        // =====================================================
        public void AppointmentCancelledByBusiness(
            int userId,
            int businessId)
        {
            NotifyCustomer(
                userId,
                "Your appointment was cancelled by the business.");
        }

        // =====================================================
        // APPOINTMENT COMPLETED
        // =====================================================
        public void AppointmentCompleted(
            int userId,
            int businessId)
        {
            NotifyCustomer(
                userId,
                "Your appointment has been marked as completed. Please leave a review!");
        }

        // =====================================================
        // PAYMENT RECEIVED
        // =====================================================
        public void PaymentReceived(
            int userId,
            int businessId,
            string serviceName,
            decimal amount)
        {
            NotifyBoth(
                userId,
                businessId,
                customerMessage: $"<i class=\"bi bi-credit-card\"></i> Payment of ₦{amount:F2} for {serviceName} was successful.",
                businessMessage: $"<i class=\"bi bi-currency-exchange\"></i> Payment of ₦{amount:F2} received for {serviceName}."
            );
        }

        // =====================================================
        // NEW REVIEW
        // =====================================================
        public void NewReview(int businessId, string businessName)
        {
            NotifyBusiness(
                businessId,
                "A new review was added to your business.");
        }

        // =====================================================
        // GET UNREAD COUNT FOR USER
        // =====================================================
        public int GetUnreadCountForUser(int userId)
        {
            return _context.Notifications
                .Count(n => n.UserId == userId && !n.IsRead);
        }

        // =====================================================
        // GET UNREAD COUNT FOR BUSINESS
        // =====================================================
        public int GetUnreadCountForBusiness(int businessId)
        {
            return _context.Notifications
                .Count(n => n.BusinessId == businessId && !n.IsRead);
        }
    }
}