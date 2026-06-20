using System;
using System.Collections.Generic;

namespace Bookify.Models;

public partial class VwAvailableSlot
{
    public int SlotId { get; set; }

    public int BusinessId { get; set; }

    public DateOnly SlotDate { get; set; }

    public TimeOnly SlotTime { get; set; }
}
