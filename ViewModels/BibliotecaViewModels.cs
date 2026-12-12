namespace MusicHubMVC.ViewModels;

public class PlaylistCardViewModel
{
    public int IdPlaylist { get; set; }
    public string Nome { get; set; } = "";
    public int TotalMusicas { get; set; }
}

public class BibliotecaIndexViewModel
{
    public List<PlaylistCardViewModel> Playlists { get; set; } = new();
    public int TotalFavoritas { get; set; }
    public string? Busca { get; set; }
    public string Ordem { get; set; } = "recentes";
}

public class MusicaLinhaViewModel
{
    public int IdMusica { get; set; }
    public string Titulo { get; set; } = "";
    public string Artista { get; set; } = "";
    public string? Capa { get; set; }
}

public class PlaylistViewModel
{
    public int IdPlaylist { get; set; }          // 0 quando for a página de Favoritas
    public string Nome { get; set; } = "";
    public bool EhFavoritas { get; set; }
    public string? Busca { get; set; }
    public string Ordem { get; set; } = "titulo";
    public List<MusicaLinhaViewModel> Musicas { get; set; } = new();
    public List<MusicaLinhaViewModel> Resultados { get; set; } = new();
}