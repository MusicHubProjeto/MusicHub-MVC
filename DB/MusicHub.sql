--integrantes do projeto MusicHub
--Anderson Pires
--Lucas Donega
--Luanda da Silva
--Narcizo Silvério
--Yarllei Thauã

-- REGRAS GERAIS DO SISTEMA MUSICHUB
-- ============================================================================
-- Usuario como entidade principal.
-- UsuarioOuvinte e Administrador como especializações de Usuario (1:1).
-- Artistas, Musica e Genero como cadastros básicos do acervo.
-- Músicas possuem relacionamento N:N com Artistas e com Generos.
-- Playlist pertence a um Usuario e possui relacionamento N:N com Musica.
-- Favoritar_Musica relaciona Usuario e Musica (N:N).
-- Inativação com regras IF (se Inativar = 1, Motivo e Prazo tornam-se obrigatórios).

USE master;
GO

CREATE DATABASE MusicHub;
GO

USE MusicHub;
GO
-- TABELA: Genero
CREATE TABLE Genero (
    ID_Genero INT IDENTITY (1, 1) PRIMARY KEY,
    Nome_Genero VARCHAR (50) NOT NULL
);
GO
-- TABELA: Artistas
CREATE TABLE Artistas (
    ID_Artista INT IDENTITY (1, 1) PRIMARY KEY,
    Nome_Artista VARCHAR (100) NOT NULL,
    Biografia VARCHAR (500),
    Data_Criacao_Artista DATETIME DEFAULT GETDATE(),
    Inativar_Artista BIT DEFAULT 0,
    Motivo_Inativacao VARCHAR (255),
    Prazo_Inativacao VARCHAR (100),
    -- Regra do IF: Se Inativar_Artista = 1, Motivo e Prazo devem ser preenchidos
    CONSTRAINT CK_Artistas_Inativacao CHECK (
        (Inativar_Artista = 0) OR 
        (Inativar_Artista = 1 AND Motivo_Inativacao IS NOT NULL AND Prazo_Inativacao IS NOT NULL)
    )
);
GO
-- TABELA: Usuario 
CREATE TABLE Usuario (
    ID_Usuario INT IDENTITY (1, 1) PRIMARY KEY,
    Nome VARCHAR (100) NOT NULL,
    Email VARCHAR (100) NOT NULL UNIQUE,
    Data_Cadastro DATETIME DEFAULT GETDATE(),
    Excluir_Usuario BIT DEFAULT 0,
    Senha VARCHAR (100) NOT NULL,
    CaminhoFoto VARCHAR (255),
    Inativar_Usuario BIT DEFAULT 0,
    Motivo_Inativacao VARCHAR (255),
    Prazo_Inativacao VARCHAR (100),
    -- Regra do IF: Se Inativar_Usuario = 1, Motivo e Prazo devem ser preenchidos
    CONSTRAINT CK_Usuario_Inativacao CHECK (
        (Inativar_Usuario = 0) OR 
        (Inativar_Usuario = 1 AND Motivo_Inativacao IS NOT NULL AND Prazo_Inativacao IS NOT NULL)
    )
);
GO
-- TABELA: UsuarioOuvinte 
CREATE TABLE UsuarioOuvinte (
    ID_Usuario_Ouvinte INT PRIMARY KEY,
    CONSTRAINT FK_UsuarioOuvinte_Usuario FOREIGN KEY (ID_Usuario_Ouvinte) REFERENCES Usuario (ID_Usuario) ON DELETE CASCADE
);
GO
-- TABELA: Administrador (Especialização de Usuario - Relacionamento 1:1)
CREATE TABLE Administrador (
    ID_Administrador INT PRIMARY KEY,
    CONSTRAINT FK_Administrador_Usuario FOREIGN KEY (ID_Administrador) REFERENCES Usuario (ID_Usuario) ON DELETE CASCADE
);
GO
-- TABELA: Musica
CREATE TABLE Musica (
    ID_Musica INT IDENTITY (1, 1) PRIMARY KEY,
    Titulo VARCHAR (200) NOT NULL,
    Duracao_Segundos INT,
    Id_Artista INT NOT NULL,
    Id_Genero INT NOT NULL,
    Status INT DEFAULT 1,
    Inativar_Musica BIT DEFAULT 0,
    Motivo_Inativacao VARCHAR (255),
    Prazo_Inativacao VARCHAR (100),
    CONSTRAINT FK_Musica_Artistas FOREIGN KEY (Id_Artista) REFERENCES Artistas (ID_Artista),
    CONSTRAINT FK_Musica_Genero FOREIGN KEY (Id_Genero) REFERENCES Genero (ID_Genero),
    -- Regra do IF: Se Inativar_Musica = 1, Motivo e Prazo devem ser preenchidos
    CONSTRAINT CK_Musica_Inativacao CHECK (
        (Inativar_Musica = 0) OR 
        (Inativar_Musica = 1 AND Motivo_Inativacao IS NOT NULL AND Prazo_Inativacao IS NOT NULL)
    )
);
GO
-- TABELA: Genero_Musica (Relacionamento N:N entre Musica e Genero)
CREATE TABLE Genero_Musica (
    ID_Musica INT NOT NULL,
    ID_Genero INT NOT NULL,
    CONSTRAINT PK_Genero_Musica PRIMARY KEY (ID_Musica, ID_Genero),
    CONSTRAINT FK_Genero_Musica_Musica FOREIGN KEY (ID_Musica) REFERENCES Musica (ID_Musica),
    CONSTRAINT FK_Genero_Musica_Genero FOREIGN KEY (ID_Genero) REFERENCES Genero (ID_Genero)
);
GO
-- TABELA: Artista_Musica (Relacionamento N:N entre Artista e Musica)
CREATE TABLE Artista_Musica (
    ID_Artista INT NOT NULL,
    ID_Musica INT NOT NULL,
    CONSTRAINT PK_Artista_Musica PRIMARY KEY (ID_Artista, ID_Musica),
    CONSTRAINT FK_Artista_Musica_Artistas FOREIGN KEY (ID_Artista) REFERENCES Artistas (ID_Artista),
    CONSTRAINT FK_Artista_Musica_Musica FOREIGN KEY (ID_Musica) REFERENCES Musica (ID_Musica)
);
GO
-- TABELA: Playlist
CREATE TABLE Playlist (
    ID_Playlists INT IDENTITY (1, 1) PRIMARY KEY,
    Nome_Playlists VARCHAR (100) NOT NULL,
    Id_Usuario INT NOT NULL,
    Data_Criacao_Playlists DATETIME DEFAULT GETDATE() NOT NULL,
    CONSTRAINT FK_Playlist_Usuario FOREIGN KEY (Id_Usuario) REFERENCES Usuario (ID_Usuario)
);
GO
-- TABELA: Playlist_Musica 
CREATE TABLE Playlist_Musica (
    ID_Playlist INT NOT NULL,
    ID_Musica INT NOT NULL,
    CONSTRAINT PK_Playlist_Musica PRIMARY KEY (ID_Playlist, ID_Musica),
    CONSTRAINT FK_Playlist_Musica_Playlist FOREIGN KEY (ID_Playlist) REFERENCES Playlist (ID_Playlists),
    CONSTRAINT FK_Playlist_Musica_Musica FOREIGN KEY (ID_Musica) REFERENCES Musica (ID_Musica)
);
GO
-- TABELA: Favoritar_Musica 
CREATE TABLE Favoritar_Musica (
    ID_Usuario INT NOT NULL,
    ID_Musica INT NOT NULL,
    CONSTRAINT PK_Favoritar_Musica PRIMARY KEY (ID_Usuario, ID_Musica),
    CONSTRAINT FK_Favoritar_Musica_Usuario FOREIGN KEY (ID_Usuario) REFERENCES Usuario (ID_Usuario),
    CONSTRAINT FK_Favoritar_Musica_Musica FOREIGN KEY (ID_Musica) REFERENCES Musica (ID_Musica)
);
GO