using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MusicHubMVC.ViewModels;

public class EditarMusicaViewModel
{
    public int IdMusica { get; set; }

    [Required(ErrorMessage = "O título da música é obrigatório.")]
    [StringLength(200)]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecione o artista principal.")]
    public int IdArtistaPrincipal { get; set; }

    [Required(ErrorMessage = "Selecione o gênero musical.")]
    public int IdGenero { get; set; }

    [Range(1, 86400, ErrorMessage = "A duração deve ser maior que zero.")]
    public int? DuracaoSegundos { get; set; }

    [Required(ErrorMessage = "O caminho ou URL do arquivo é obrigatório.")]
    [StringLength(500)]
    public string CaminhoArquivo { get; set; } = string.Empty;

    public string Status { get; set; } = "ativo";

    [StringLength(255)]
    public string? MotivoInativacao { get; set; }

    public DateOnly? PrazoInativacao { get; set; }

    public int TotalPlaylists { get; set; }

    public int TotalFavoritos { get; set; }

    public List<SelectListItem> ArtistasDisponiveis { get; set; } = new();

    public List<SelectListItem> GenerosDisponiveis { get; set; } = new();
}