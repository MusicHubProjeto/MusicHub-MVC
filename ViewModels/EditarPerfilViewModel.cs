using System.ComponentModel.DataAnnotations;

namespace MusicHubMVC.ViewModels;

/// <summary>Dados do formulário "Editar perfil" (o próprio usuário edita o próprio perfil).</summary>
public class EditarPerfilViewModel
{
    [Required(ErrorMessage = "Informe seu nome.")]
    [StringLength(100, ErrorMessage = "O nome pode ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe seu e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(100, ErrorMessage = "O e-mail pode ter no máximo 100 caracteres.")]
    public string Email { get; set; } = string.Empty;

    // --- Troca de senha (opcional: se ficar tudo em branco, a senha continua a mesma) ---
    [DataType(DataType.Password)]
    public string? SenhaAtual { get; set; }

    [DataType(DataType.Password)]
    [MinLength(6, ErrorMessage = "A nova senha deve ter pelo menos 6 caracteres.")]
    public string? NovaSenha { get; set; }

    [DataType(DataType.Password)]
    [Compare(nameof(NovaSenha), ErrorMessage = "A confirmação não é igual à nova senha.")]
    public string? ConfirmarSenha { get; set; }

    // --- Foto ---
    public string? CaminhoFoto { get; set; }     // foto atual (vem do banco)
    public IFormFile? Foto { get; set; }         // nova foto escolhida no formulário
    public bool RemoverFoto { get; set; }        // marcou "remover minha foto"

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
