using System;
using System.Collections.Generic;

namespace Bookify.Models;

public partial class Payment
{
    public int PaymentId { get; set; }
    public int AppointmentId { get; set; }
    public string? PaymentReference { get; set; }
    public string? PaymentStatus { get; set; }
    public decimal Amount { get; set; }
    public DateTime? CreatedAt { get; set; }
    public virtual Appointment Appointment { get; set; } = null!;
}