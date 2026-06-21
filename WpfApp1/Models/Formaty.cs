using System;
using System.Collections.Generic;

namespace KolekcjaPlytApp.Models;

public partial class Formaty
{
    public int IdFormatu { get; set; }

    public string TypNosnika { get; set; } = null!;

    public string? Edycja { get; set; }

    public virtual ICollection<Egzemplarz> Egzemplarz { get; set; } = new List<Egzemplarz>();
}
