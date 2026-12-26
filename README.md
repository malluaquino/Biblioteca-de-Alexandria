# 📚 Biblioteca de Alexandria

Sistema de gerenciamento de biblioteca desenvolvido em C# com Windows Forms e SQL Server, como projeto individual do curso de Sistemas de Informação.

## Sobre o projeto

A aplicação permite o gerenciamento de livros e usuários, com funcionalidades diferentes para administradores e usuários comuns. Os dados são armazenados em um banco de dados SQL Server.

## Funcionalidades

- Cadastro e autenticação de usuários;
- Acesso diferenciado para administradores e usuários comuns;
- Cadastro, consulta, alteração e exclusão de livros;
- Gerenciamento de usuários pelo painel administrativo;
- Criação e gerenciamento de lista de desejos de livros;
- Consulta automática de endereço por CEP utilizando a API ViaCEP;
- Validação de dados nos cadastros;
- Armazenamento e consulta de informações no banco de dados.

## Tecnologias utilizadas

- C#
- Windows Forms
- .NET Framework 4.7.2
- SQL Server
- ADO.NET
- API ViaCEP

## Organização do projeto

O código está organizado em três partes principais:

- **Models:** classes que representam os dados da aplicação;
- **BLL:** regras de negócio e validações;
- **DAL:** comunicação e operações com o banco de dados.

## Banco de dados

O projeto utiliza SQL Server. O script de criação do banco e das tabelas está disponível na pasta `BANCO DE DADOS`.

## Demonstração

Vídeo demonstrativo do funcionamento do projeto:
https://youtu.be/bHfBbyB4qn0


## Autoria

Projeto individual desenvolvido para fins acadêmicos no curso de Sistemas de Informação.
