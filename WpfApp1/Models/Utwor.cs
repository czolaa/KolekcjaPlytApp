using System;
using System.Collections.Generic;

namespace KolekcjaPlytApp.Models;

public partial class Utwor
{
    public int IdUtworu { get; set; }

    public string Tytul { get; set; } = null!;

    public int? NrSciezki { get; set; }

    public TimeOnly? CzasTrwania { get; set; }

    public int IdAlbumu { get; set; }

    public virtual Album IdAlbumuNavigation { get; set; } = null!;
}
