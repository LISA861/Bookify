using System;
using System.Collections.Generic;

namespace Bookify.Models;

public partial class Service
{
    public int ServiceId { get; set; }

    public int BusinessId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int DurationMinutes { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public virtual Business Business { get; set; } = null!;

    public virtual ICollection<Appointment> Appointments { get; set; }
        = new List<Appointment>();
}