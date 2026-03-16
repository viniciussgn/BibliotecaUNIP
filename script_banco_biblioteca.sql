CREATE DATABASE BibliotecaPIM;
GO

USE BibliotecaPIM;
GO

CREATE TABLE Usuarios (
    IdUsuario INT PRIMARY KEY IDENTITY(1,1),
    Nome VARCHAR(120) NOT NULL,
    CPF VARCHAR(14) NOT NULL UNIQUE,
    Email VARCHAR(120),
    Telefone VARCHAR(20),
    TipoUsuario VARCHAR(30) NOT NULL,
    Ativo BIT NOT NULL DEFAULT 1
);
GO

CREATE TABLE Livros (
    IdLivro INT PRIMARY KEY IDENTITY(1,1),
    Titulo VARCHAR(150) NOT NULL,
    Autor VARCHAR(120) NOT NULL,
    Categoria VARCHAR(80),
    ISBN VARCHAR(20),
    AnoPublicacao INT NOT NULL,
    Quantidade INT NOT NULL,
    Disponivel BIT NOT NULL DEFAULT 1
);
GO

CREATE TABLE Emprestimos (
    IdEmprestimo INT PRIMARY KEY IDENTITY(1,1),
    IdLivro INT NOT NULL,
    IdUsuario INT NOT NULL,
    DataEmprestimo DATETIME NOT NULL,
    DataPrevistaDevolucao DATETIME NOT NULL,
    DataDevolucao DATETIME NULL,
    Status VARCHAR(20) NOT NULL,
    CONSTRAINT FK_Emprestimos_Livros FOREIGN KEY (IdLivro) REFERENCES Livros(IdLivro),
    CONSTRAINT FK_Emprestimos_Usuarios FOREIGN KEY (IdUsuario) REFERENCES Usuarios(IdUsuario)
);
GO

INSERT INTO Usuarios (Nome, CPF, Email, Telefone, TipoUsuario)
VALUES
('Ana Souza', '123.456.789-00', 'ana@email.com', '(15)99999-1111', 'Aluno'),
('Carlos Lima', '987.654.321-00', 'carlos@email.com', '(15)99999-2222', 'Professor');
GO

INSERT INTO Livros (Titulo, Autor, Categoria, ISBN, AnoPublicacao, Quantidade, Disponivel)
VALUES
('Engenharia de Software', 'Ian Sommerville', 'Tecnologia', '9788543024974', 2019, 3, 1),
('Use a Cabeça! C#', 'Jennifer Greene', 'Programação', '9788576083306', 2011, 2, 1),
('Banco de Dados', 'Carlos Alberto Heuser', 'Banco de Dados', '9788577803828', 2009, 4, 1);
GO

INSERT INTO Emprestimos (IdLivro, IdUsuario, DataEmprestimo, DataPrevistaDevolucao, Status)
VALUES
(1, 1, GETDATE(), DATEADD(DAY, 7, GETDATE()), 'Aberto');
GO
