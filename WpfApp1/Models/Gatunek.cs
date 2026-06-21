using System;
using System.Collections.Generic;

namespace KolekcjaPlytApp.Models;

public partial class Gatunek
{
    public int IdGatunku { get; set; }

    public string Nazwa { get; set; } = null!;

    public virtual ICollection<Album> IdAlbumu { get; set; } = new List<Album>();
}
