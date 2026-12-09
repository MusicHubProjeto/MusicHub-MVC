using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MusicHubMVC.ViewModels;
public class LoginViewModels
{
    [Required(ErrorMessage = "Informe o e-mail.")]
     public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Informe a senha.")]
    public string Senha { get; set; } = null!;
}