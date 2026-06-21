using System;
using System.Collections.Generic;

namespace KolekcjaPlytApp.Models;

public partial class Egzemplarz
{
    public int IdEgzemplarza { get; set; }

    public int? RokWydania { get; set; }

    public string? StanNosnika { get; set; }

    public string? StanOpakowania { get; set; }

    public string? NrKatalogowy { get; set; }

    public string? DiscogsId { get; set; }

    public DateOnly? DataZakupu { get; set; }

    public decimal? CenaNabycia { get; set; }

    public string? MiejsceZakupu { get; set; }

    public int? OcenaMuzyczna { get; set; }

    public string? Status { get; set; }

    public int IdAlbumu { get; set; }

    public int IdFormatu { get; set; }

    public virtual Album IdAlbumuNavigation { get; set; } = null!;

    public virtual Formaty IdFormatuNavigation { get; set; } = null!;

    public virtual ICollection<Wypozyczenie> Wypozyczenie { get; set; } = new List<Wypozyczenie>();
}
