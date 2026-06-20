using System;
using System.Collections.Generic;

namespace Bookify.Models;

public partial class Appointment
{
    public int AppointmentId { get; set; }

    public int UserId { get; set; }

    public int BusinessId { get; set; }

    public int SlotId { get; set; }

    public DateOnly AppointmentDate { get; set; }
    public TimeOnly AppointmentTime { get; set; }

    public string? Status { get; set; }

    public decimal? Price { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Business Business { get; set; } = null!;

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual TimeSlot Slot { get; set; } = null!;

    public virtual User User { get; set; } = null!;

    public int? ServiceId { get; set; }

    public virtual Service? Service { get; set; }
}
