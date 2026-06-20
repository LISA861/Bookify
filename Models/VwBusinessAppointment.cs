using System;
using System.Collections.Generic;

namespace Bookify.Models;

public partial class VwBusinessAppointment
{
    public int AppointmentId { get; set; }

    public int BusinessId { get; set; }

    public string BusinessName { get; set; } = null!;

    public string CustomerName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public DateOnly AppointmentDate { get; set; }

    public TimeOnly AppointmentTime { get; set; }

    public string? Status { get; set; }

    public decimal? Price { get; set; }
}
