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

-- ATENCAO: este script APAGA o banco MusicHub existente e cria tudo novamente.
-- Faça backup antes de executar se houver dados que queira preservar.
IF DB_ID('MusicHub') IS NOT NULL
BEGIN
    ALTER DATABASE MusicHub SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE MusicHub;
END;
GO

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

-- ============================================================================
-- Adicioanando conteudos nas tabelas
-- ============================================================================

insert into Genero(NomeGenero)
values
('Sertanejo'),
('Pop & R&B'),
('Pop'),
('R&B'),
('Funk'),
('Pop & Funk'),
('Rock')
GO

insert into Artistas(NomeArtista, Biografia)
values
('Luan Santana', 'Cantor e compositor sertanejo brasileiro nascido em Campo Grande (MS), em 1991. Estourou nacionalmente ainda adolescente com o sucesso Meteoro e se consolidou como um dos maiores nomes do sertanejo universitario, com shows lotados e musicas romanticas.'),
('Henrique & Juliano', 'Dupla sertaneja brasileira conhecida pelas baladas romanticas e pelas apresentacoes energicas. Ganhou grande projecao nacional e coleciona sucessos nas plataformas de streaming.'),
('Amy Winehouse', 'Cantora e compositora britanica (1983-2011), conhecida pela voz marcante e por misturar soul, jazz e R&B. Seu album Back to Black (2006), com a faixa Rehab, deu a ela varios Grammys e a transformou em um dos maiores simbolos da musica do seculo XXI.'),
('Michael Jackson', 'Cantor, dancarino e compositor norte-americano (1958-2009), conhecido como o Rei do Pop. Comecou na infancia no Jackson 5 e, como solista, lancou Thriller (1982), o album mais vendido da historia. Revolucionou o videoclipe e a danca no pop.'),
('The Weeknd', 'Nome artistico de Abel Tesfaye, cantor e compositor canadense nascido em 1990. Une R&B, pop e sons sombrios e eletronicos. Ficou mundialmente famoso com sucessos como Blinding Lights e Starboy.'),
('SZA', 'Nome artistico de Solana Rowe, cantora e compositora norte-americana nascida em 1989. Referencia do R&B alternativo, ganhou destaque com o album Ctrl (2017) e confirmou o sucesso com SOS (2022), conhecido por letras pessoais e vulneraveis.'),
('Rihanna', 'Cantora, empresaria e atriz nascida em Barbados, em 1988. Revelada em 2005, acumulou hits como Umbrella, Diamonds e Work. E uma das artistas que mais venderam no mundo e tambem fundadora da marca de beleza Fenty Beauty.'),
('Mariah Carey', 'Cantora e compositora norte-americana, famosa pela voz poderosa e pelo registro vocal muito amplo. Soma dezenas de sucessos e e conhecida como a Rainha do Natal, gracas a All I Want for Christmas Is You, que volta as paradas todo fim de ano.'),
('Zé Neto & Cristiano', 'Dupla sertaneja brasileira formada por Ze Neto e Cristiano. Ficou muito conhecida pelo estilo animado e por musicas de sucesso nas plataformas de streaming, alem de shows com grande publico por todo o pais.'),
('Matheus & Kauan', 'Dupla sertaneja brasileira formada por Matheus e Kauan. Conquistou o publico com musicas romanticas e de grande alcance nas plataformas digitais, tornando-se uma das duplas em destaque do sertanejo atual.'),
('MC Lan', 'Cantor de funk brasileiro, conhecido pelo estilo marcante e por parcerias de sucesso. Tem grande presenca nas plataformas de streaming e nas redes sociais.'),
('MC Du Black', 'Cantor de funk brasileiro, parte da nova geracao do estilo. Ganhou visibilidade com musicas que viralizaram nas redes sociais e nas plataformas de streaming.'),
('Péricles', 'Cantor e compositor brasileiro de pagode e samba. Ficou muito conhecido como vocalista do grupo Exaltasamba e, depois, seguiu carreira solo, com musicas romanticas que se tornaram classicos do pagode.'),
('Chris Brown', 'Cantor, dancarino e compositor norte-americano nascido em 1989. Estourou em 2005 com Run It! e e conhecido por unir R&B e pop, alem de coreografias elaboradas. Tem varios hits e premios ao longo da carreira.'),
('Black Eyed Peas', 'Grupo norte-americano de hip hop e pop formado por will.i.am, apl.de.ap e Taboo, com a cantora J. Rey Soul. Ganhou fama mundial com hits como I Gotta Feeling e Where Is the Love?, e tem Grammys na carreira.'),
('Tyler, the Creator', 'Rapper, produtor e artista visual norte-americano nascido em 1991. Cofundador do coletivo Odd Future, e conhecido pelo estilo criativo e experimental, com albuns como Igor e Call Me If You Get Lost, premiados com o Grammy.'),
('Chase Atlantic', 'Banda australiana de pop alternativo e R&B formada pelos irmaos Mitchel e Clinton Cave e por Christian Anthony. Tem som sombrio e atmosferico e ganhou grande publico mundial, principalmente com a musica Swim.'),
('MC Fioti', 'Cantor de funk brasileiro de Sao Paulo. Ficou mundialmente conhecido em 2017 com o hit Bum Bum Tam Tam, que viralizou nas redes sociais e alcancou centenas de milhoes de visualizacoes.'),
('Teriyaki Boyz', 'Supergrupo japones de hip hop formado em 2005, que reuniu nomes da cena de Toquio. Ficou famoso mundialmente por Tokyo Drift (Fast & Furious), tema do filme Velozes e Furiosos: Desafio em Toquio.'),
('Kehlani', 'Cantora e compositora norte-americana de R&B nascida em Oakland, em 1995. Comecou a carreira ainda jovem e ganhou destaque com mixtapes e o album SweetSexySavage, sendo reconhecida pelas letras sinceras e pela voz suave.'),
('MC Livinho', 'Cantor de funk brasileiro conhecido pelas musicas de batida marcante e pelo grande alcance nas redes sociais e plataformas de streaming, com hits que se espalharam pelos bailes e playlists do pais.'),
('MC Leozin', 'Cantor de funk brasileiro, parte da nova geracao do genero, que ganhou projecao com musicas divulgadas nas redes sociais e nas plataformas de streaming.'),
('Menos é Mais', 'Grupo brasileiro de pagode, conhecido pelo som romantico e por apresentacoes ao vivo animadas. Conquistou publico com musicas de grande alcance nas plataformas de streaming.'),
('Menor MG', 'Artista da nova geracao do funk brasileiro, conhecido pelas musicas divulgadas nas redes sociais e nas plataformas de streaming.'),
('Suel', 'Artista brasileiro da nova geracao da musica popular, que ganhou espaco com musicas divulgadas nas plataformas de streaming e nas redes sociais.'),
('Anitta', 'Nome artistico de Larissa de Macedo Machado, cantora, compositora e empresaria carioca nascida em 1993. Comecou no funk e se tornou a maior artista pop brasileira, com sucessos como Show das Poderosas e Envolver, alem de carreira internacional.'),
('Justin Bieber', 'Cantor e compositor canadense nascido em 1994. Descoberto no YouTube ainda adolescente, estourou com Baby em 2010. Soma muitos hits internacionais, como Sorry e Peaches, e e um dos artistas mais ouvidos do mundo.'),
('MC Jvila', 'Cantor de funk brasileiro, parte da nova geracao do estilo, que ganhou visibilidade com musicas divulgadas nas redes sociais e nas plataformas de streaming.'),
('Yago Oproprio', 'Cantor e compositor brasileiro de pop e R&B, ganhou destaque com letras romanticas e melodicas. Construiu sua carreira nas plataformas digitais e conquistou um publico jovem fiel.'),
('MC Zaquin', 'Cantor de funk brasileiro da nova geracao, conhecido por musicas que ganharam alcance nas redes sociais e nas plataformas de streaming.'),
('IVYSON', 'Cantor e compositor brasileiro de pop e R&B, parte da nova geracao da musica nacional. Ganhou destaque com musicas romanticas divulgadas nas plataformas digitais.'),
('Pedro Sampaio', 'DJ, produtor e cantor brasileiro de funk e musica eletronica. Ficou nacionalmente conhecido por levar o funk para pistas e festivais, com milhoes de reproducoes nas plataformas de streaming.'),
('Cafuné', 'Banda brasileira de indie e pop alternativo. Seu som mistura melodias suaves e letras intimistas, e conquistou publico jovem com musicas que viralizaram nas redes sociais e plataformas de streaming.'),
('Anavitória', 'Dupla brasileira de MPB e pop formada por Ana Caetano e Vitoria Falcao, naturais de Palmas (TO). Conhecida pelas vozes suaves e pelo folk-pop, ficou famosa com a musica Trevo (Tu).')
GO

INSERT INTO Genero (NomeGenero)
VALUES
('Pagode'),
('Hip Hop')
GO

INSERT INTO Artistas (NomeArtista, Biografia)
VALUES
('Jorge & Mateus', 'Dupla sertaneja brasileira formada por Jorge e Mateus, com grande projecao nacional no sertanejo universitario.'),
('Artista MusicHub', 'Espaco reservado para musicas que ainda estao sem artista definido.')
GO

INSERT INTO Musica (Titulo, CaminhoArquivo)
VALUES
('Acordando o Prédio', '/img/capa-Acordando.png'),
('Aquela Pessoa', '/img/capa-AquelaPessoa.png'),
('Back to Black', '/img/capa-BackToBlack.png'),
('Thriller', '/img/capa-Thriller.png'),
('Starboy', '/img/capa-Starboy.png'),
('Saturn', '/img/capa-Saturn.png'),
('Shut Up and Drive', '/img/capa-Shutup.png'),
('Obsessed', '/img/capa-Obsessed.png'),
('Foguete', '/img/capa-Foguete.png'),
('Assumi', '/img/capa-Assumi.png'),
('Open the Tcheka', '/img/capa-OpenTheTcheka.png'),
('Gaiola', '/img/capa-Gaiola.png'),
('Chicago', '/img/capa-Chicago.png'),
('Sogrão', '/img/capa-Sograo.png'),
('Mar', '/img/capa-Mar.png'),
('Cadeira', '/img/capa-Cadeira.png'),
('Anjos', '/img/capa-Anjos.png'),
('Durou', '/img/capa-Durou.png'),
('Gimme', '/img/capa-Gimme.png'),
('Rock That Body', '/img/capa-Rock.png'),
('See You Again', '/img/capa-Seeyou.png'),
('Swim', '/img/capa-Swin.png'),
('Tam Tam', '/img/capa-Tamtam.png'),
('Tokyo Drift', '/img/capa-Tokyo.png'),
('Gangsta', '/img/capa-Gangsta.png'),
('Passa', '/img/capa-Passa.png'),
('Ex', '/img/capa-Ex.png'),
('Corda', '/img/capa-Corda.png'),
('Confia', '/img/capa-Lapada.png'),
('Pescador', '/img/capa-Pescador.png'),
('Pôr do Sol', '/img/capa-Vitamina.png'),
('Imagina Só', '/img/capa-Imagina.png'),
('Imprevisto', '/img/capa-Imprevisto.png'),
('Pirogada Quente', '/img/capa-Quente.png'),
('Girassol', '/img/capa-Girassol.png'),
('Escada', '/img/capa-Escada.png'),
('Tekit', '/img/capa-Tekit.png'),
('Tenta Acreditar', '/img/capa-TentaAcreditar.png'),
('Peaches', '/img/capa-Peaches.png')
GO

INSERT INTO ArtistaMusica (IdArtista, IdMusica, Principal)
SELECT a.IdArtista, m.IdMusica, 1
FROM (VALUES
    ('Acordando o Prédio', 'Luan Santana'),
    ('Aquela Pessoa', 'Henrique & Juliano'),
    ('Back to Black', 'Amy Winehouse'),
    ('Thriller', 'Michael Jackson'),
    ('Starboy', 'The Weeknd'),
    ('Saturn', 'SZA'),
    ('Shut Up and Drive', 'Rihanna'),
    ('Obsessed', 'Mariah Carey'),
    ('Foguete', 'Zé Neto & Cristiano'),
    ('Assumi', 'Matheus & Kauan'),
    ('Open the Tcheka', 'MC Lan'),
    ('Gaiola', 'MC Du Black'),
    ('Chicago', 'Michael Jackson'),
    ('Sogrão', 'Luan Santana'),
    ('Mar', 'Luan Santana'),
    ('Cadeira', 'Matheus & Kauan'),
    ('Anjos', 'Jorge & Mateus'),
    ('Durou', 'Péricles'),
    ('Gimme', 'Chris Brown'),
    ('Rock That Body', 'Black Eyed Peas'),
    ('See You Again', 'Tyler, the Creator'),
    ('Swim', 'Chase Atlantic'),
    ('Tam Tam', 'MC Fioti'),
    ('Tokyo Drift', 'Teriyaki Boyz'),
    ('Gangsta', 'Kehlani'),
    ('Passa', 'MC Livinho'),
    ('Ex', 'MC Leozin'),
    ('Corda', 'Menos é Mais'),
    ('Confia', 'Menos é Mais'),
    ('Pescador', 'Menor MG'),
    ('Pôr do Sol', 'Suel'),
    ('Imagina Só', 'Artista MusicHub'),
    ('Imprevisto', 'Artista MusicHub'),
    ('Pirogada Quente', 'Artista MusicHub'),
    ('Girassol', 'Artista MusicHub'),
    ('Escada', 'Artista MusicHub'),
    ('Tekit', 'Artista MusicHub'),
    ('Tenta Acreditar', 'Artista MusicHub'),
    ('Peaches', 'Justin Bieber')
) AS v (Titulo, Artista)
JOIN Musica   m ON m.Titulo      = v.Titulo
JOIN Artistas a ON a.NomeArtista = v.Artista;
GO

-- ============================================================================
-- Associando cada musica ao seu genero (N:N)
-- Os IDs sao obtidos pelas consultas, sem depender da numeracao IDENTITY.
-- ============================================================================

INSERT INTO GeneroMusica (IdMusica, IdGenero)
SELECT m.IdMusica, g.IdGenero
FROM (VALUES
    ('Acordando o Prédio', 'Sertanejo'),
    ('Aquela Pessoa', 'Sertanejo'),
    ('Back to Black', 'R&B'),
    ('Thriller', 'Pop'),
    ('Starboy', 'Pop & R&B'),
    ('Saturn', 'R&B'),
    ('Shut Up and Drive', 'Pop'),
    ('Obsessed', 'Pop & R&B'),
    ('Foguete', 'Sertanejo'),
    ('Assumi', 'Sertanejo'),
    ('Open the Tcheka', 'Funk'),
    ('Gaiola', 'Funk'),
    ('Chicago', 'Pop'),
    ('Sogrão', 'Sertanejo'),
    ('Mar', 'Sertanejo'),
    ('Cadeira', 'Sertanejo'),
    ('Anjos', 'Sertanejo'),
    ('Durou', 'Pagode'),
    ('Gimme', 'R&B'),
    ('Rock That Body', 'Pop & Funk'),
    ('See You Again', 'Hip Hop'),
    ('Swim', 'Pop & R&B'),
    ('Tam Tam', 'Funk'),
    ('Tokyo Drift', 'Hip Hop'),
    ('Gangsta', 'R&B'),
    ('Passa', 'Funk'),
    ('Ex', 'Funk'),
    ('Corda', 'Pagode'),
    ('Confia', 'Pagode'),
    ('Pescador', 'Funk'),
    ('Pôr do Sol', 'Pagode'),
    ('Imagina Só', 'Pop'),
    ('Imprevisto', 'Pop'),
    ('Pirogada Quente', 'Pop'),
    ('Girassol', 'Pop'),
    ('Escada', 'Pop'),
    ('Tekit', 'Pop'),
    ('Tenta Acreditar', 'Pop'),
    ('Peaches', 'Pop')
) AS v (Titulo, NomeGenero)
INNER JOIN Musica m ON m.Titulo = v.Titulo
INNER JOIN Genero g ON g.NomeGenero = v.NomeGenero
WHERE NOT EXISTS (
    SELECT 1
    FROM GeneroMusica gm
    WHERE gm.IdMusica = m.IdMusica
      AND gm.IdGenero = g.IdGenero
);
GO

INSERT INTO Usuario (Nome, Email, Tipo, Senha, CaminhoFoto) VALUES
    ('Anderson Pires',  'anderson@musichub.com', 'A', 'hash_exemplo_anderson_0001', 'fotos/anderson.jpg'),
    ('Lucas Donega',    'lucas@musichub.com',    'O', 'hash_exemplo_lucas_0002',    'fotos/lucas.jpg'),
    ('Luanda da Silva', 'luanda@musichub.com',   'A', 'hash_exemplo_luanda_0003',   NULL),
    ('Narcizo Silvério','narcizo@musichub.com',  'O', 'hash_exemplo_narcizo_0004',  NULL);

