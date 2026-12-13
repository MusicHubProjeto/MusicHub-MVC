using System.ComponentModel.DataAnnotations;

namespace MusicHubMVC.ViewModels;

public class EditarPerfilViewModel
{
    [Required(ErrorMessage = "Informe seu nome.")]
    [StringLength(100, ErrorMessage = "O nome pode ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [StringLength(100, ErrorMessage = "O e-mail pode ter no máximo 100 caracteres.")]
    public string Email { get; set; } = "";

    public string? CaminhoFoto { get; set; }
    public IFormFile? Foto { get; set; }
    public bool RemoverFoto { get; set; }

    [DataType(DataType.Password)]
    public string? SenhaAtual { get; set; }

    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "A senha deve ter de 3 a 100 caracteres.")]
    public string? NovaSenha { get; set; }

    [DataType(DataType.Password)]
    [Compare(nameof(NovaSenha), ErrorMessage = "As senhas não conferem.")]
    public string? ConfirmarSenha { get; set; }

    public string Iniciais
    {
        get
        {
            var partes = (Nome ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return partes.Length == 0 ? "?"
                 : partes.Length == 1 ? partes[0][..1].ToUpper()
                 : (partes[0][..1] + partes[^1][..1]).ToUpper();
        }
    }
}