using System;
using System.Collections.Generic;

namespace KolekcjaPlytApp.Models;

public partial class Artysta
{
    public int IdArtysty { get; set; }

    public string Nazwa { get; set; } = null!;

    public string? Kraj { get; set; }

    public int? RokZalozenia { get; set; }

    public virtual ICollection<Album> Album { get; set; } = new List<Album>();
}
