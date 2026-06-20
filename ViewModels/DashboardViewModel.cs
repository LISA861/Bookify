using Bookify.Models;

namespace Bookify.ViewModels
{
    public class DashboardViewModel
    {
        // =====================================================
        // APPOINTMENT STATS
        // =====================================================
        public int TotalAppointments { get; set; }
        public int CompletedAppointments { get; set; }
        public int CancelledAppointments { get; set; }
        public int UpcomingAppointments { get; set; }

        // =====================================================
        // CUSTOMER STATS
        // =====================================================
        public int TotalCustomers { get; set; }

        // =====================================================
        // REVENUE
        // =====================================================
        public decimal TotalRevenue { get; set; }
        public decimal MonthlyRevenue { get; set; }

        // =====================================================
        // RATINGS
        // =====================================================
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }

        // =====================================================
        // RECENT DATA
        // =====================================================
        public List<Appointment> RecentAppointments { get; set; } = new();
        public List<Notification> RecentNotifications { get; set; } = new();

        // =====================================================
        // BUSINESS INFO
        // =====================================================
        public string? BusinessName { get; set; }
        public string? BusinessImage { get; set; }
        public bool IsPublic { get; set; }
        public bool ProfileCompleted { get; set; }
        public string? MostBookedDay { get; set; }
    }
}