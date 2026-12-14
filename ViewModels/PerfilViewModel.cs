namespace MusicHubMVC.ViewModels;

public class PerfilPlaylistViewModel
{
    public int IdPlaylist { get; set; }
    public string Nome { get; set; } = "";
    public int QtdMusicas { get; set; }
}

public class PerfilViewModel
{
    public string Nome { get; set; } = "";
    public string Email { get; set; } = "";
    public string? CaminhoFoto { get; set; }
    public string TipoDescricao { get; set; } = "";
    public int QtdPlaylists { get; set; }
    public int QtdFavoritas { get; set; }
    public List<PerfilPlaylistViewModel> Playlists { get; set; } = new();

    public string Iniciais
    {
        get
        {
            var partes = Nome.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return partes.Length == 0 ? "?"
                 : partes.Length == 1 ? partes[0][..1].ToUpper()
                 : (partes[0][..1] + partes[^1][..1]).ToUpper();
        }
    }
}