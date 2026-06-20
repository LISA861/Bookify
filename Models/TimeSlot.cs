using System;
using System.Collections.Generic;

namespace Bookify.Models;

public partial class TimeSlot
{
    public int SlotId { get; set; }

    public int BusinessId { get; set; }

    public DateOnly SlotDate { get; set; }
    public TimeOnly SlotTime { get; set; }

    public bool? IsBooked { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual Business Business { get; set; } = null!;
}
