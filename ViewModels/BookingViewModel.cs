namespace Bookify.ViewModels
{
    public class BookingViewModel
    {
        public int BusinessId { get; set; }
        public int ServiceId { get; set; }
        public int SlotId { get; set; }
        public string? SelectedDate { get; set; }
        public string? SelectedTime { get; set; }

        // Display info (passed to view)
        public string? BusinessName { get; set; }
        public string? ServiceName { get; set; }
        public decimal ServicePrice { get; set; }
        public string? BusinessImage { get; set; }
    }
}