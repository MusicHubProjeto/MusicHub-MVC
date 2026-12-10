using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MusicHubMVC.ViewModels;

public class CadastroViewModels
{
     [Required(ErrorMessage = "Informe seu nome.")]
    [StringLength(100, ErrorMessage = "O nome pode ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = null!;

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [StringLength(100, ErrorMessage = "O e-mail pode ter no máximo 100 caracteres.")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Crie uma senha.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "A senha deve ter de 8 a 100 caracteres.")]
    public string Senha { get; set; } = null!;

    [Required(ErrorMessage = "Confirme a senha.")]
    [Compare("Senha", ErrorMessage = "As senhas não conferem.")]
    public string ConfirmarSenha { get; set; } = null!;

   
}


