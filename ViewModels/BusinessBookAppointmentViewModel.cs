using System;

namespace Bookify.ViewModels
{
    public class BusinessBookAppointmentViewModel
    {
        public int BusinessId { get; set; }

        public int SelectedUserId { get; set; }

        public int SelectedSlotId { get; set; }

        public DateTime Date { get; set; }
    }
}