using System;
using System.Collections.Generic;

namespace KolekcjaPlytApp.Models;

public partial class Album
{
    public int IdAlbumu { get; set; }

    public string Tytul { get; set; } = null!;

    public int? RokPublikacji { get; set; }

    public string? OkladkaUrl { get; set; }

    public int IdArtysty { get; set; }

    public int? IdWytworni { get; set; }

    public virtual ICollection<Egzemplarz> Egzemplarz { get; set; } = new List<Egzemplarz>();

    public virtual Artysta IdArtystyNavigation { get; set; } = null!;

    public virtual Wytwornia? IdWytworniNavigation { get; set; }

    public virtual ICollection<Utwor> Utwor { get; set; } = new List<Utwor>();

    public virtual ICollection<Gatunek> IdGatunku { get; set; } = new List<Gatunek>();
}
