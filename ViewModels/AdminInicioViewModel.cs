using MusicHubMVC.Models;

namespace MusicHubMVC.ViewModels;

public class AdminInicioViewModel
{
    public string PrimeiroNomeAdmin { get; set; } = "Administrador";

    // Métricas Gerais
    public int TotalUsuarios { get; set; }
    public int UsuariosAtivos { get; set; }
    public int UsuariosInativos { get; set; }

    public int TotalMusicas { get; set; }
    public int MusicasAtivas { get; set; }
    public int MusicasInativas { get; set; }

    public int TotalArtistas { get; set; }
    public int ArtistasAtivos { get; set; }
    public int ArtistasInativos { get; set; }

    // Percentagens para as barras de progresso
    public int PercentualUsuariosAtivos => TotalUsuarios > 0
        ? (int)Math.Round((double)UsuariosAtivos / TotalUsuarios * 100)
        : 0;

    public int PercentualMusicasAtivas => TotalMusicas > 0
        ? (int)Math.Round((double)MusicasAtivas / TotalMusicas * 100)
        : 0;

    public int PercentualArtistasAtivos => TotalArtistas > 0
        ? (int)Math.Round((double)ArtistasAtivos / TotalArtistas * 100)
        : 0;

    // Lista de Cadastros Recentes
    public List<Usuario> CadastrosRecentes { get; set; } = new();
}