using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Genero
{
    public int IdGenero { get; set; }

    public string NomeGenero { get; set; } = null!;

    public virtual ICollection<Musica> IdMusica { get; set; } = new List<Musica>();
}
