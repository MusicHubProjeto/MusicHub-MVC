using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Musica
{
    public int IdMusica { get; set; }

    public string Titulo { get; set; } = null!;

    public int? DuracaoSegundos { get; set; }

    public string CaminhoArquivo { get; set; } = null!;

    public bool InativarMusica { get; set; }

    public string? MotivoInativacao { get; set; }

    public DateOnly? PrazoInativacao { get; set; }

    public virtual ArtistaMusica? ArtistaMusica { get; set; }

    public virtual ICollection<Genero> IdGenero { get; set; } = new List<Genero>();

    public virtual ICollection<Playlist> IdPlaylist { get; set; } = new List<Playlist>();

    public virtual ICollection<Usuario> IdUsuario { get; set; } = new List<Usuario>();
}
