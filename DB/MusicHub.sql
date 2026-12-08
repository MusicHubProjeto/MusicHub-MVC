-- integrantes do projeto MusicHub
-- Anderson Pires
-- Lucas Donega
-- Luanda da Silva
-- Narcizo Silverio
-- Yarllei Thaua

-- ============================================================================
-- REGRAS GERAIS DO SISTEMA MUSICHUB (versao revisada)
-- ============================================================================
-- Padrao de nomenclatura: PascalCase, sem underscores em tabelas e colunas.
--   Chaves: Id + NomeDaTabela (ex.: IdUsuario, IdMusica, IdPlaylist).
--   Constraints/indices usam prefixo (PK_, FK_, UQ_, CK_, IX_, UX_).
--
-- Usuario e a entidade principal.
-- UsuarioOuvinte e Administrador sao especializacoes de Usuario (1:1),
--   mutuamente exclusivas (controle pela coluna Usuario.Tipo + FK composta).
-- Artistas, Musica e Genero sao cadastros basicos do acervo.
-- Musica possui relacionamento N:N com Artistas e com Generos
--   (apenas pelas tabelas associativas; sem FK direta em Musica).
-- Playlist pertence a um Usuario e possui relacionamento N:N com Musica.
-- FavoritarMusica relaciona Usuario e Musica (N:N).
-- Inativacao: se Inativar = 1, Motivo (nao vazio) e Prazo sao obrigatorios.
-- Exclusao de usuario: logica pela flag ExcluirUsuario; o DELETE fisico,
--   quando usado, propaga em cascata para os dados dependentes.
-- ============================================================================

USE master;
GO

IF DB_ID('MusicHub') IS NULL
    CREATE DATABASE MusicHub;
GO

USE MusicHub;
GO

-- ============================================================================
-- TABELA: Genero
-- ============================================================================
CREATE TABLE Genero (
    IdGenero INT IDENTITY (1, 1) PRIMARY KEY,
    NomeGenero VARCHAR (50) NOT NULL,
    CONSTRAINT UQ_Genero_NomeGenero UNIQUE (NomeGenero)
);
GO

-- ============================================================================
-- TABELA: Artistas
-- ============================================================================
CREATE TABLE Artistas (
    IdArtista INT IDENTITY (1, 1) PRIMARY KEY,
    NomeArtista VARCHAR (100) NOT NULL,
    Biografia VARCHAR (500),
    DataCriacaoArtista DATETIME NOT NULL DEFAULT GETDATE(),
    InativarArtista BIT NOT NULL DEFAULT 0,
    MotivoInativacao VARCHAR (255),
    PrazoInativacao DATE,
    -- Regra do IF: Se InativarArtista = 1, Motivo e Prazo devem ser preenchidos
    CONSTRAINT CK_Artistas_Inativacao CHECK (
        (InativarArtista = 0) OR
        (InativarArtista = 1
            AND MotivoInativacao IS NOT NULL
            AND LEN(LTRIM(RTRIM(MotivoInativacao))) > 0
            AND PrazoInativacao IS NOT NULL)
    )
);
GO

-- ============================================================================
-- TABELA: Usuario
-- Tipo: 'O' = Ouvinte | 'A' = Administrador
-- ============================================================================
CREATE TABLE Usuario (
    IdUsuario INT IDENTITY (1, 1) PRIMARY KEY,
    Nome VARCHAR (100) NOT NULL,
    Email VARCHAR (100) NOT NULL,
    Tipo CHAR (1) NOT NULL,
    DataCadastro DATETIME NOT NULL DEFAULT GETDATE(),
    ExcluirUsuario BIT NOT NULL DEFAULT 0,
    Senha VARCHAR (255) NOT NULL,          -- armazenar sempre o HASH da senha
    CaminhoFoto VARCHAR (255),
    InativarUsuario BIT NOT NULL DEFAULT 0,
    MotivoInativacao VARCHAR (255),
    PrazoInativacao DATE,
    CONSTRAINT UQ_Usuario_Email UNIQUE (Email),
    -- Necessario para a FK composta das especializacoes
    CONSTRAINT UQ_Usuario_IdUsuario_Tipo UNIQUE (IdUsuario, Tipo),
    CONSTRAINT CK_Usuario_Tipo CHECK (Tipo IN ('O', 'A')),
    -- Regra do IF: Se InativarUsuario = 1, Motivo e Prazo devem ser preenchidos
    CONSTRAINT CK_Usuario_Inativacao CHECK (
        (InativarUsuario = 0) OR
        (InativarUsuario = 1
            AND MotivoInativacao IS NOT NULL
            AND LEN(LTRIM(RTRIM(MotivoInativacao))) > 0
            AND PrazoInativacao IS NOT NULL)
    )
);
GO

-- ============================================================================
-- TABELA: UsuarioOuvinte (Especializacao de Usuario - 1:1)
-- A coluna Tipo so aceita 'O', garantindo que o usuario seja Ouvinte.
-- ============================================================================
CREATE TABLE UsuarioOuvinte (
    IdUsuarioOuvinte INT PRIMARY KEY,
    Tipo CHAR (1) NOT NULL DEFAULT 'O',
    CONSTRAINT CK_UsuarioOuvinte_Tipo CHECK (Tipo = 'O'),
    CONSTRAINT FK_UsuarioOuvinte_Usuario FOREIGN KEY (IdUsuarioOuvinte, Tipo)
        REFERENCES Usuario (IdUsuario, Tipo) ON DELETE CASCADE
);
GO

-- ============================================================================
-- TABELA: Administrador (Especializacao de Usuario - 1:1)
-- A coluna Tipo so aceita 'A', garantindo que o usuario seja Administrador.
-- ============================================================================
CREATE TABLE Administrador (
    IdAdministrador INT PRIMARY KEY,
    Tipo CHAR (1) NOT NULL DEFAULT 'A',
    CONSTRAINT CK_Administrador_Tipo CHECK (Tipo = 'A'),
    CONSTRAINT FK_Administrador_Usuario FOREIGN KEY (IdAdministrador, Tipo)
        REFERENCES Usuario (IdUsuario, Tipo) ON DELETE CASCADE
);
GO

-- ============================================================================
-- TABELA: Musica
-- Artistas e generos sao ligados pelas tabelas N:N abaixo.
-- ============================================================================
CREATE TABLE Musica (
    IdMusica INT IDENTITY (1, 1) PRIMARY KEY,
    Titulo VARCHAR (200) NOT NULL,
    DuracaoSegundos INT,
    CaminhoArquivo VARCHAR (500) NOT NULL,   -- preferir caminho relativo ou URL
    InativarMusica BIT NOT NULL DEFAULT 0,
    MotivoInativacao VARCHAR (255),
    PrazoInativacao DATE,
    CONSTRAINT UQ_Musica_CaminhoArquivo UNIQUE (CaminhoArquivo),
    CONSTRAINT CK_Musica_CaminhoArquivo CHECK (LEN(LTRIM(RTRIM(CaminhoArquivo))) > 0),
    CONSTRAINT CK_Musica_DuracaoSegundos CHECK (DuracaoSegundos IS NULL OR DuracaoSegundos > 0),
    -- Regra do IF: Se InativarMusica = 1, Motivo e Prazo devem ser preenchidos
    CONSTRAINT CK_Musica_Inativacao CHECK (
        (InativarMusica = 0) OR
        (InativarMusica = 1
            AND MotivoInativacao IS NOT NULL
            AND LEN(LTRIM(RTRIM(MotivoInativacao))) > 0
            AND PrazoInativacao IS NOT NULL)
    )
);
GO

-- ============================================================================
-- TABELA: GeneroMusica (N:N entre Musica e Genero)
-- ============================================================================
CREATE TABLE GeneroMusica (
    IdMusica INT NOT NULL,
    IdGenero INT NOT NULL,
    CONSTRAINT PK_GeneroMusica PRIMARY KEY (IdMusica, IdGenero),
    CONSTRAINT FK_GeneroMusica_Musica FOREIGN KEY (IdMusica)
        REFERENCES Musica (IdMusica) ON DELETE CASCADE,
    CONSTRAINT FK_GeneroMusica_Genero FOREIGN KEY (IdGenero)
        REFERENCES Genero (IdGenero)
);
GO

-- ============================================================================
-- TABELA: ArtistaMusica (N:N entre Artistas e Musica)
-- Principal = 1 indica o artista principal da musica.
-- ============================================================================
CREATE TABLE ArtistaMusica (
    IdArtista INT NOT NULL,
    IdMusica INT NOT NULL,
    Principal BIT NOT NULL DEFAULT 0,
    CONSTRAINT PK_ArtistaMusica PRIMARY KEY (IdArtista, IdMusica),
    CONSTRAINT FK_ArtistaMusica_Artistas FOREIGN KEY (IdArtista)
        REFERENCES Artistas (IdArtista),
    CONSTRAINT FK_ArtistaMusica_Musica FOREIGN KEY (IdMusica)
        REFERENCES Musica (IdMusica) ON DELETE CASCADE
);
GO

-- Garante no maximo UM artista principal por musica
CREATE UNIQUE INDEX UX_ArtistaMusica_Principal
    ON ArtistaMusica (IdMusica)
    WHERE Principal = 1;
GO

-- ============================================================================
-- TABELA: Playlist
-- ============================================================================
CREATE TABLE Playlist (
    IdPlaylist INT IDENTITY (1, 1) PRIMARY KEY,
    NomePlaylist VARCHAR (100) NOT NULL,
    IdUsuario INT NOT NULL,
    DataCriacaoPlaylist DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT UQ_Playlist_IdUsuario_NomePlaylist UNIQUE (IdUsuario, NomePlaylist),
    CONSTRAINT FK_Playlist_Usuario FOREIGN KEY (IdUsuario)
        REFERENCES Usuario (IdUsuario) ON DELETE CASCADE
);
GO

-- ============================================================================
-- TABELA: PlaylistMusica (N:N entre Playlist e Musica)
-- ============================================================================
CREATE TABLE PlaylistMusica (
    IdPlaylist INT NOT NULL,
    IdMusica INT NOT NULL,
    CONSTRAINT PK_PlaylistMusica PRIMARY KEY (IdPlaylist, IdMusica),
    CONSTRAINT FK_PlaylistMusica_Playlist FOREIGN KEY (IdPlaylist)
        REFERENCES Playlist (IdPlaylist) ON DELETE CASCADE,
    CONSTRAINT FK_PlaylistMusica_Musica FOREIGN KEY (IdMusica)
        REFERENCES Musica (IdMusica)
);
GO

-- ============================================================================
-- TABELA: FavoritarMusica (N:N entre Usuario e Musica)
-- ============================================================================
CREATE TABLE FavoritarMusica (
    IdUsuario INT NOT NULL,
    IdMusica INT NOT NULL,
    CONSTRAINT PK_FavoritarMusica PRIMARY KEY (IdUsuario, IdMusica),
    CONSTRAINT FK_FavoritarMusica_Usuario FOREIGN KEY (IdUsuario)
        REFERENCES Usuario (IdUsuario) ON DELETE CASCADE,
    CONSTRAINT FK_FavoritarMusica_Musica FOREIGN KEY (IdMusica)
        REFERENCES Musica (IdMusica)
);
GO

-- ============================================================================
-- INDICES para consultas inversas (a PK composta cobre apenas o 1o campo)
-- ============================================================================
CREATE INDEX IX_GeneroMusica_IdGenero ON GeneroMusica (IdGenero);
CREATE INDEX IX_ArtistaMusica_IdMusica ON ArtistaMusica (IdMusica);
CREATE INDEX IX_PlaylistMusica_IdMusica ON PlaylistMusica (IdMusica);
CREATE INDEX IX_FavoritarMusica_IdMusica ON FavoritarMusica (IdMusica);
GO