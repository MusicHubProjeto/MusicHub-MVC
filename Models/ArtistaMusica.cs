using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class ArtistaMusica
{
    public int IdArtista { get; set; }

    public int IdMusica { get; set; }

    public bool Principal { get; set; }

    public virtual Artistas IdArtistaNavigation { get; set; } = null!;

    public virtual Musica IdMusicaNavigation { get; set; } = null!;
}
