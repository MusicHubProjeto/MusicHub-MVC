using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class UsuarioOuvinte
{
    public int IdUsuarioOuvinte { get; set; }

    public string Tipo { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
