namespace MusicHubMVC.ViewModels;

/// <summary>Uma música exibida num card de carrossel.</summary>
public class CardMusica
{
    public int Id { get; set; }
    public string Titulo { get; set; } = "";
    public string Artista { get; set; } = "";
    public string Capa { get; set; } = "";   // URL da imagem
}

public class CardArtista
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Genero { get; set; } = "";
    public string Foto { get; set; } = "";   // URL da imagem
}

/// <summary>Um carrossel de músicas (título + cards). Usado pela partial _CarrosselMusicas.</summary>
public class CarrosselMusicasViewModel
{
    public string Titulo { get; set; } = "";
    public string? Subtitulo { get; set; }
    public List<CardMusica> Itens { get; set; } = new();

    /// <summary>Quantos cards aparecem de uma vez no desktop (3 a 6). Em telas menores diminui sozinho.</summary>
    public int Colunas { get; set; } = 4;

    /// <summary>Cards menores (texto e capa reduzidos).</summary>
    public bool Pequeno { get; set; }

    /// <summary>
    /// Preenchido só para o visitante: o card vira um link para o login
    /// e o botão de play não aparece.
    /// </summary>
    public string? UrlLogin { get; set; }
}

/// <summary>Dados da Home (a mesma classe serve para a Home com login e para a do visitante).</summary>
public class HomeViewModel
{
    public string Saudacao { get; set; } = "";
    public string PrimeiroNome { get; set; } = "";
    public string NomeCompleto { get; set; } = "";
    public string? CaminhoFoto { get; set; }   // ex.: "/imgs/usuarios/abc.jpg" (vem do banco)

    public CardMusica? Destaque { get; set; }
    public List<CarrosselMusicasViewModel> Carrosseis { get; set; } = new();
    public List<CardArtista> Artistas { get; set; } = new();

    // Rotas do login do grupo (só o visitante usa)
    public string UrlLogin { get; set; } = "";
    public string UrlCadastro { get; set; } = "";
}
