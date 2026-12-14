using System.ComponentModel.DataAnnotations;


namespace MusicHubMVC.ViewModels;


public class EditarUsuarioViewModel
{
    public int IdUsuario { get; set; }


    [Required(ErrorMessage = "O nome completo é obrigatório.")]
    [StringLength(100)]
    public string Nome { get; set; } = string.Empty;


    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;


    public string Tipo { get; set; } = "O";


    public DateTime DataCadastro { get; set; }


    public string Status { get; set; } = "ativo";


    [StringLength(255)]
    public string? MotivoInativacao { get; set; }


    public DateOnly? PrazoInativacao { get; set; }
}