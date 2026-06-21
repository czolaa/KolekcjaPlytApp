using System;
using System.Collections.Generic;

namespace KolekcjaPlytApp.Models;

public partial class Wytwornia
{
    public int IdWytworni { get; set; }

    public string Nazwa { get; set; } = null!;

    public virtual ICollection<Album> Album { get; set; } = new List<Album>();
}
