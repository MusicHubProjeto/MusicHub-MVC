<p align="center">

<img src="wwwroot/img/LogoMusicHub.svg" alt="Logo" width="540" />

</p>

<p align="center">

<img src="https://img.shields.io/badge/license-mit-brightgreen?style=for-the-badge" />

</p>

**# 🎵 MusicHub – Plataforma de Músicas, Playlists e Favoritos**

**## 📖 Descrição**

Este projeto tem como objetivo desenvolver uma plataforma web para a MusicHub, uma startup de tecnologia e entretenimento que busca aproximar pessoas da música. A solução permite que os usuários descubram músicas, conheçam artistas, criem playlists personalizadas e organizem seus favoritos em um único lugar, enquanto a equipe administrativa mantém o catálogo organizado e atualizado, reduzindo problemas como cadastros duplicados, informações incompletas e processos manuais.

**## 🛠️ Tecnologias Utilizadas**

- Linguagem de programação "C#"
- ASP.NET Core MVC (Framework)
- Entity Framework Core (ORM)
- SQL Server (Banco de dados)
- Razor Views (.cshtml)
- HTML e CSS
- Visual Studio / Visual Studio Code (Editor de texto)
- Git e GitHub (Controle de versão, com branches separadas por camada)

**## ⚙️ Funcionamento**

O sistema possui dois perfis de acesso: ****Usuário**** e ****Administrador****. O usuário realiza login com e-mail e senha, pesquisa músicas, favorita suas preferidas, cria e gerencia playlists e edita seu perfil. O administrador é responsável por manter o catálogo, realizando cadastros, edições e gerenciamento das informações da plataforma.

Cada requisição feita pelo navegador é recebida por um ****Controller****, que consulta ou altera os dados por meio dos ****Models**** (com Entity Framework Core e SQL Server) e devolve o resultado em uma ****View****, que exibe as informações ao usuário.

Obs.: O desenvolvimento está sendo realizado em branches diferentes, uma para cada camada do MVC (Models, Views e Controllers), que são unidas ao final do projeto.

**## 🔄 Fluxo do Sistema**

```

Usuário (Navegador)

↓

Controller (recebe a requisição)

↓

Model / AppDbContext (Entity Framework Core)

↓

Banco de Dados (SQL Server)

↓

View (Razor) → resposta exibida ao Usuário

```

**## 🧠 Integração das Tecnologias**

- C# e ASP.NET Core MVC: estruturam a aplicação e organizam o código em camadas.
- Model: representa os dados e as regras do domínio (ex.: Usuario, Administrador, Favoritos).
- View: define as telas do sistema, separadas por perfil (VisaoUsuario e VisaoAdministrador).
- Controller: recebe as requisições e conecta os Models às Views.
- Entity Framework Core: faz a comunicação entre o código C# e o banco de dados.
- SQL Server: armazena e relaciona as informações da plataforma.

Essa integração permite uma aplicação organizada, de fácil manutenção e preparada para acompanhar o crescimento da MusicHub.

**## 📁 Estrutura do Projeto**

```

MusicHub/

├── Controllers/        → Controllers da aplicação (ex.: HomeController)

├── Data/               → AppDbContext (contexto do Entity Framework)

├── Models/             → Classes de domínio e ViewModels

└── Views/

├── VisaoAdministrador/   → Cadastrar, Editar, HomeAdmin, Listar

└── VisaoUsuario/         → Login, Cadastro, Home, Perfil, EditarPerfil,

Favoritas, Playlists, ListarPlaylists, SobreNos

```

**## 🚀 Como Executar**

```bash

git clone <url-do-repositorio>

cd MusicHub-MVC

dotnet run

```

Obs.: Antes de executar, configure a connection string do SQL Server criando um arquivo `.env`.

**## 👥 Autores**

## 👥 Autores

- * [Anderson Pires de Almeida Junior](https://github.com/judetur-gif)
- * [Luanda da Silva Leite](https://github.com/luandasilval)
- * [Lucas de Oliveira Donega](https://github.com/lucasdonega)
- * [Narcizo Silvério de Almeida](https://github.com/narcizosilverio)
- * [Yarllei Thauã França Silva](https://github.com/yarlleith)

**## 📅 Informações do Projeto**

Versão: 1.0

Data de Entrega: 11/12/2026