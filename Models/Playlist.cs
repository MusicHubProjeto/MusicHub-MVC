using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Playlist
{
    public int IdPlaylist { get; set; }

    public string NomePlaylist { get; set; } = null!;

    public int IdUsuario { get; set; }

    public DateTime DataCriacaoPlaylist { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<Musica> IdMusica { get; set; } = new List<Musica>();
}
