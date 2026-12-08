using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Artistas
{
    public int IdArtista { get; set; }

    public string NomeArtista { get; set; } = null!;

    public string? Biografia { get; set; }

    public DateTime DataCriacaoArtista { get; set; }

    public bool InativarArtista { get; set; }

    public string? MotivoInativacao { get; set; }

    public DateOnly? PrazoInativacao { get; set; }

    public virtual ICollection<ArtistaMusica> ArtistaMusica { get; set; } = new List<ArtistaMusica>();
}
