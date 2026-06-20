using System;
using System.Collections.Generic;

namespace Bookify.Models;

public partial class Category
{
    public int CategoryId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<Business> Businesses { get; set; } = new List<Business>();
}
