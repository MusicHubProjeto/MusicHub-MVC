using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Administrador
{
    public int IdAdministrador { get; set; }

    public string Tipo { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
