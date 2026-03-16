Sistema de Biblioteca

Projeto acadêmico desenvolvido para o **PIM III (Projeto Integrado Multidisciplinar)** do curso de **CST em Análise e Desenvolvimento de Sistemas – UNIP**.

O objetivo do projeto é desenvolver um **sistema de biblioteca em C#**, com interface gráfica em **Windows Forms**, para auxiliar no controle de livros, usuários, empréstimos e devoluções, organizando os processos de forma mais prática, rápida e segura.



Sobre o projeto

Este sistema foi pensado para atender as necessidades básicas de uma biblioteca, permitindo o gerenciamento do acervo e o controle das movimentações realizadas no dia a dia.

A proposta busca aplicar, na prática, conceitos estudados em disciplinas como:

- Banco de Dados
- Análise de Sistemas Orientado a Objetos
- Programação Orientada a Objetos I
- Engenharia de Software II
- Projetos de Interfaces para Usuário



Objetivo

Desenvolver um sistema de biblioteca com interface desktop, capaz de facilitar o cadastro, a consulta e o controle de empréstimos de livros, contribuindo para uma administração mais eficiente do acervo.



Funcionalidades principais

- Cadastro de livros
- Cadastro de usuários
- Consulta de acervo
- Controle de empréstimos
- Controle de devoluções
- Pesquisa de registros
- Organização das informações da biblioteca
- Integração com banco de dados
- Interface simples e intuitiva



Tecnologias utilizadas

- C#
- Windows Forms
- Programação Orientada a Objetos
- Banco de Dados Relacional
- SQL
- Visual Studio



Estrutura do sistema

O sistema foi dividido em módulos para facilitar a organização e o desenvolvimento:

Módulos principais

- Login* 
  Responsável pelo acesso ao sistema.

- Cadastro de Livros  
  Permite registrar, editar, excluir e consultar livros.

- Cadastro de Usuários  
  Responsável pelo gerenciamento dos usuários da biblioteca.

- Empréstimos
  Realiza o controle de retirada de livros.

- Devoluções  
  Registra a devolução e atualiza a disponibilidade do acervo.

- Consultas e Pesquisas  
  Permite localizar informações com mais facilidade.


Possível estrutura de pastas

bash
SistemaBiblioteca/
│
├── Forms/
│   ├── FrmLogin.cs
│   ├── FrmMenu.cs
│   ├── FrmLivros.cs
│   ├── FrmUsuarios.cs
│   ├── FrmEmprestimos.cs
│   └── FrmDevolucoes.cs
│
├── Models/
│   ├── Livro.cs
│   ├── Usuario.cs
│   ├── Emprestimo.cs
│   └── Devolucao.cs
│
├── Data/
│   ├── Conexao.cs
│   └── ScriptsBanco.sql
│
├── README.md
└── SistemaBiblioteca.sln
