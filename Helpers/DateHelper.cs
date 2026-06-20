namespace Bookify.Helpers
{
    public static class DateHelper
    {
        // =====================================================
        // IS PAST DATE
        // =====================================================
        public static bool IsPastDate(DateOnly date)
        {
            return date < DateOnly.FromDateTime(DateTime.Today);
        }

        public static bool IsPastDate(DateTime date)
        {
            return date.Date < DateTime.Today;
        }

        // =====================================================
        // IS TODAY
        // =====================================================
        public static bool IsToday(DateOnly date)
        {
            return date == DateOnly.FromDateTime(DateTime.Today);
        }

        // =====================================================
        // IS WEEKEND
        // =====================================================
        public static bool IsWeekend(DateOnly date)
        {
            return date.DayOfWeek == DayOfWeek.Saturday ||
                   date.DayOfWeek == DayOfWeek.Sunday;
        }

        public static bool IsWeekend(DateTime date)
        {
            return date.DayOfWeek == DayOfWeek.Saturday ||
                   date.DayOfWeek == DayOfWeek.Sunday;
        }

        // =====================================================
        // IS VALID BOOKING DATE
        // (not past, not more than 90 days ahead)
        // =====================================================
        public static bool IsValidBookingDate(DateOnly date)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var maxDate = DateOnly.FromDateTime(DateTime.Today.AddDays(90));

            return date >= today && date <= maxDate;
        }

        // =====================================================
        // GET NEXT N WORKING DAYS
        // =====================================================
        public static List<DateOnly> GetNextWorkingDays(
            int count,
            List<int> openDaysOfWeek)
        {
            var result = new List<DateOnly>();
            var date = DateOnly.FromDateTime(DateTime.Today);

            while (result.Count < count)
            {
                if (openDaysOfWeek.Contains((int)date.DayOfWeek))
                    result.Add(date);

                date = date.AddDays(1);
            }

            return result;
        }

        // =====================================================
        // FORMAT DATE FOR DISPLAY
        // =====================================================
        public static string FormatDate(DateOnly date)
        {
            return date.ToString("dddd, MMMM d yyyy");
        }

        public static string FormatDate(DateTime date)
        {
            return date.ToString("dddd, MMMM d yyyy");
        }

        // =====================================================
        // FORMAT TIME FOR DISPLAY
        // =====================================================
        public static string FormatTime(TimeOnly time)
        {
            return time.ToString("hh:mm tt");
        }

        // =====================================================
        // FORMAT DATE SHORT (e.g. "Mon, Jan 6")
        // =====================================================
        public static string FormatDateShort(DateOnly date)
        {
            return date.ToString("ddd, MMM d");
        }

        // =====================================================
        // GET FRIENDLY DATE (Today / Tomorrow / date)
        // =====================================================
        public static string GetFriendlyDate(DateOnly date)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var tomorrow = today.AddDays(1);

            if (date == today) return "Today";
            if (date == tomorrow) return "Tomorrow";

            return FormatDate(date);
        }

        // =====================================================
        // GET DAY NAME FROM INT
        // =====================================================
        public static string GetDayName(int dayOfWeek)
        {
            return ((DayOfWeek)dayOfWeek).ToString();
        }

        // =====================================================
        // DAYS UNTIL APPOINTMENT
        // =====================================================
        public static int DaysUntil(DateOnly date)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            return date.DayNumber - today.DayNumber;
        }
    }
}