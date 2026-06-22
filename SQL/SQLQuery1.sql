CREATE DATABASE ITLIE;
GO
USE ITLIE;
GO

-- 1. Tabela de Artistas (Quem publica as obras)
CREATE TABLE Artista (
    Id_Artista INT IDENTITY(1,1) PRIMARY KEY,
    Nome VARCHAR(150) NOT NULL,
    Email VARCHAR(150) UNIQUE NOT NULL,
    DataCadastro DATETIME DEFAULT GETDATE()
);

-- 2. Tabela de Usuários/Visitantes (Quem consome, curte e comenta)
CREATE TABLE Usuario (
    Id_Usuario INT IDENTITY(1,1) PRIMARY KEY,
    Nome VARCHAR(150) NOT NULL,
    Email VARCHAR(150) UNIQUE NOT NULL,
    DataCadastro DATETIME DEFAULT GETDATE()
);

-- 3. Tabela de Obras (Vídeos, Fotos e Áudios)
CREATE TABLE Obra (
    Id_Obra INT IDENTITY(1,1) PRIMARY KEY,
    Id_Artista INT NOT NULL,            
    Titulo VARCHAR(150) NOT NULL,
    Descricao TEXT,                     
    Tipo VARCHAR(20) NOT NULL,          -- 'Fotografia', 'Video' ou 'Audio'
    Url_Arquivo VARCHAR(MAX) NOT NULL,   
    Ano INT NOT NULL,
    DataCadastro DATETIME DEFAULT GETDATE(),
    
    CONSTRAINT FK_Obra_Artista FOREIGN KEY (Id_Artista) REFERENCES Artista(Id_Artista)
);

-- 4. Tabela de Likes
CREATE TABLE Like_Obra (
    Id_Usuario INT NOT NULL,
    Id_Obra INT NOT NULL,
    DataLike DATETIME DEFAULT GETDATE(),

    PRIMARY KEY (Id_Usuario, Id_Obra), 
    CONSTRAINT FK_Like_Usuario FOREIGN KEY (Id_Usuario) REFERENCES Usuario(Id_Usuario),
    CONSTRAINT FK_Like_Obra FOREIGN KEY (Id_Obra) REFERENCES Obra(Id_Obra)
);

-- 5. Nova Tabela de Comentários
CREATE TABLE Comentario_Obra (
    Id_Comentario INT IDENTITY(1,1) PRIMARY KEY, -- ID próprio, pois o mesmo usuário pode comentar várias vezes
    Id_Usuario INT NOT NULL,
    Id_Obra INT NOT NULL,
    Texto TEXT NOT NULL,                         -- O comentário em si
    DataComentario DATETIME DEFAULT GETDATE(),

    -- Chaves Estrangeiras para garantir que o usuário e a obra existem
    CONSTRAINT FK_Comentario_Usuario FOREIGN KEY (Id_Usuario) REFERENCES Usuario(Id_Usuario),
    CONSTRAINT FK_Comentario_Obra FOREIGN KEY (Id_Obra) REFERENCES Obra(Id_Obra)
);  


USE ITLIE;
GO

-- 1. Adicionando o campo de Senha na tabela de Artistas
ALTER TABLE Artista
ADD Senha VARCHAR(255) NOT NULL;
GO

-- 2. Adicionando o campo de Senha na tabela de Usuários
ALTER TABLE Usuario
ADD Senha VARCHAR(255) NOT NULL;
GO


ALTER TABLE Like_Obra DROP CONSTRAINT PK_Like_Obra;
GO

-- 2. Agora sim, permite que o Id_Usuario seja nulo (vazio)
ALTER TABLE Like_Obra ALTER COLUMN Id_Usuario INT NULL;
GO

-- 3. Cria uma nova chave primária auto-incremento (Id_Like) independente e moderna
ALTER TABLE Like_Obra ADD Id_Like INT IDENTITY(1,1) NOT NULL;
ALTER TABLE Like_Obra ADD CONSTRAINT PK_Like_Obra_Nova PRIMARY KEY (Id_Like);
GO

-- 4. Adiciona o campo do Artista e a sua chave estrangeira
ALTER TABLE Like_Obra ADD Id_Artista INT NULL;
ALTER TABLE Like_Obra ADD CONSTRAINT FK_Like_Obra_Artista FOREIGN KEY (Id_Artista) REFERENCES Artista(Id_Artista);
GO


-- ==========================================
-- AJUSTE NA TABELA COMENTARIO_OBRA
-- ==========================================

-- 5. Permite que o Id_Usuario seja nulo nos comentários (aqui não há trava de PK)
ALTER TABLE Comentario_Obra ALTER COLUMN Id_Usuario INT NULL;
GO

-- 6. Adiciona o campo do Artista e a sua chave estrangeira
ALTER TABLE Comentario_Obra ADD Id_Artista INT NULL;
ALTER TABLE Comentario_Obra ADD CONSTRAINT FK_Comentario_Obra_Artista FOREIGN KEY (Id_Artista) REFERENCES Artista(Id_Artista);
GO

