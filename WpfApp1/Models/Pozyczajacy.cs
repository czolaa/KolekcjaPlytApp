using System;
using System.Collections.Generic;

namespace KolekcjaPlytApp.Models;

public partial class Pozyczajacy
{
    public int IdPozyczajacego { get; set; }

    public string Imie { get; set; } = null!;

    public string Nazwisko { get; set; } = null!;

    public string? Telefon { get; set; }

    public virtual ICollection<Wypozyczenie> Wypozyczenie { get; set; } = new List<Wypozyczenie>();
}
