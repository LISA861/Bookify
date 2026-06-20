using Bookify.Models;

namespace Bookify.Services
{
    public class SlotGenerationService
    {
        private readonly BookifyDbContext _context;

        public SlotGenerationService(BookifyDbContext context)
        {
            _context = context;
        }

        // =====================================================
        // GENERATE SLOTS FOR ONE BUSINESS
        // =====================================================
        public int GenerateSlots(
            int businessId,
            int daysAhead = 14,
            int intervalMinutes = 60)
        {
            var hours = _context.BusinessHours
                .Where(h => h.BusinessId == businessId && h.IsOpen)
                .ToList();

            if (!hours.Any())
                return 0;

            int slotsCreated = 0;

            for (int i = 0; i < daysAhead; i++)
            {
                var date = DateOnly.FromDateTime(DateTime.Today.AddDays(i));

                int dayOfWeek = (int)date.DayOfWeek;

                var schedule = hours
                    .FirstOrDefault(h => h.DayOfWeek == dayOfWeek);

                if (schedule == null)
                    continue;

                slotsCreated += CreateSlotsForDay(
                    businessId,
                    date,
                    schedule.StartTime,
                    schedule.EndTime,
                    intervalMinutes);
            }

            _context.SaveChanges();

            return slotsCreated;
        }

        // =====================================================
        // GENERATE SLOTS FOR ALL BUSINESSES
        // =====================================================
        public void GenerateSlotsForAllBusinesses(
            int daysAhead = 14,
            int intervalMinutes = 60)
        {
            var businessIds = _context.Businesses
                .Where(b => b.IsPublic && b.ProfileCompleted)
                .Select(b => b.BusinessId)
                .ToList();

            foreach (var businessId in businessIds)
            {
                GenerateSlots(businessId, daysAhead, intervalMinutes);
            }
        }

        // =====================================================
        // CREATE SLOTS FOR A SINGLE DAY
        // =====================================================
        public int CreateSlotsForDay(
            int businessId,
            DateOnly date,
            TimeOnly startTime,
            TimeOnly endTime,
            int intervalMinutes = 60)
        {
            int count = 0;

            TimeOnly current = startTime;

            while (current < endTime)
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

                    count++;
                }

                current = current.AddMinutes(intervalMinutes);
            }

            return count;
        }

        // =====================================================
        // CLEAR FUTURE UNBOOKED SLOTS FOR A BUSINESS
        // =====================================================
        public void ClearFutureSlots(int businessId)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            var slots = _context.TimeSlots
                .Where(s =>
                    s.BusinessId == businessId &&
                    s.SlotDate >= today &&
                    s.IsBooked == false)
                .ToList();

            _context.TimeSlots.RemoveRange(slots);
            _context.SaveChanges();
        }

        // =====================================================
        // CLEAR PAST UNBOOKED SLOTS (CLEANUP)
        // =====================================================
        public void CleanupPastSlots()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            var oldSlots = _context.TimeSlots
                .Where(s =>
                    s.SlotDate < today &&
                    s.IsBooked == false)
                .ToList();

            _context.TimeSlots.RemoveRange(oldSlots);
            _context.SaveChanges();
        }
    }
}