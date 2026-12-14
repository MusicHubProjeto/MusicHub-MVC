using System.ComponentModel.DataAnnotations;

namespace MusicHubMVC.ViewModels;

public class EditarArtistaViewModel
{
    public int IdArtista { get; set; }

    [Required(ErrorMessage = "O nome do artista é obrigatório.")]
    [StringLength(100)]
    public string NomeArtista { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Biografia { get; set; }

    public DateTime DataCriacaoArtista { get; set; }

    public int TotalMusicas { get; set; }

    public string Status { get; set; } = "ativo";

    [StringLength(255)]
    public string? MotivoInativacao { get; set; }

    public DateOnly? PrazoInativacao { get; set; }
}