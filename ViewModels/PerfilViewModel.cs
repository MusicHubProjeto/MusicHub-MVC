namespace MusicHubMVC.ViewModels;

/// <summary>Dados da tela de Perfil (tudo vem do banco).</summary>
public class PerfilViewModel
{
    public int IdUsuario { get; set; }
    public string Nome { get; set; } = "";
    public string Email { get; set; } = "";
    public string Tipo { get; set; } = "";            // "O" = Ouvinte, "A" = Administrador
    public string? CaminhoFoto { get; set; }          // ex.: "/imgs/usuarios/abc.jpg"

    public int QtdPlaylists { get; set; }
    public int QtdFavoritas { get; set; }
    public List<PerfilPlaylistItem> Playlists { get; set; } = new();

    public string TipoDescricao => Tipo == "A" ? "ADMINISTRADOR" : "PERFIL DO USUÁRIO";

    /// <summary>"Ana Souza Lima" vira "AL" (primeira letra do primeiro e do último nome).</summary>
    public string Iniciais
    {
        get
        {
            var partes = Nome.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (partes.Length == 0) return "?";
            if (partes.Length == 1) return partes[0][..1].ToUpper();
            return (partes[0][..1] + partes[^1][..1]).ToUpper();
        }
    }
}

public class PerfilPlaylistItem
{
    public int IdPlaylist { get; set; }
    public string Nome { get; set; } = "";
    public int QtdMusicas { get; set; }
}
