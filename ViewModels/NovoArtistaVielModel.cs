using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MusicHubMVC.ViewModels;

public class NovoArtistaViewModel
{
    [Required(ErrorMessage = "O nome artístico é obrigatório.")]
    [StringLength(100)]
    public string NomeArtistico { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecione um gênero principal.")]
    public string Genero { get; set; } = string.Empty;

    public string? Pais { get; set; } = "brasil";

    [StringLength(1000)]
    public string? Biografia { get; set; }

    [Url(ErrorMessage = "Informe uma URL válida (ex: https://...).")]
    public string? LinkOficial { get; set; }

    public IFormFile? FotoArtista { get; set; }

    public string Status { get; set; } = "ativo";

    [StringLength(255)]
    public string? MotivoInativacao { get; set; }

    public DateOnly? PrazoInativacao { get; set; }

    public List<SelectListItem> GenerosDisponiveis { get; set; } = new();
}