using System;
using System.Collections.Generic;

namespace Bookify.Models;

public partial class BusinessHour
{
    public int HourId { get; set; }

    public int BusinessId { get; set; }

    public int DayOfWeek { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public bool IsOpen { get; set; }

    public virtual Business Business { get; set; } = null!;
}