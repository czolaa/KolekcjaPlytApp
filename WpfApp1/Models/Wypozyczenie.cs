using System;
using System.Collections.Generic;

namespace KolekcjaPlytApp.Models;

public partial class Wypozyczenie
{
    public int IdWypozyczenia { get; set; }

    public DateOnly DataWydania { get; set; }

    public DateOnly? PlanowanaDataZwrotu { get; set; }

    public DateOnly? RzeczywistaDataZwrotu { get; set; }

    public int IdEgzemplarza { get; set; }

    public int IdPozyczajacego { get; set; }

    public virtual Egzemplarz IdEgzemplarzaNavigation { get; set; } = null!;

    public virtual Pozyczajacy IdPozyczajacegoNavigation { get; set; } = null!;
}
