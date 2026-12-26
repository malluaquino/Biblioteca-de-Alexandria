create database dbBIBLIOTECA
 go

 use  dbBIBLIOTECA
 go

 CREATE TABLE Endereco (
            cd_endereco int primary key identity (1,1),
            qt_CEP int,
            sg_estado char(2),
            nm_cidade varchar (100),
            nm_rua varchar (150),
            nm_bairro varchar (150),
            
 )

 create table Usuario (
        cd_usuario int primary key identity (1,1),
        nm_usuario varchar(100) not null,
        nm_user varchar (50) unique not null,
        ds_email varchar (100) unique not null,
        ds_senha varchar (255) not null, --espaço grandao pra criptografar
        qt_telefone int,
        ic_admin bit default 0, -- 0 pra usuario comun e 1 pra admin
        cd_endereco int not null foreign key references Endereco
 )

 create table Livro(
        cd_livro int primary key identity (1,1),
        nm_livro varchar (150) not null,
        nm_editora varchar (100),
        aa_ano smallint,
        nm_autor varchar (100),
        qt_edicao int,
        nm_genero varchar (50)
 )

 create table Lista_Usuario(
        cd_lista int primary key identity (1,1),
        cd_usuario int not null foreign key references Usuario,
        cd_livro int not null foreign key references Livro
 )
go

ALTER TABLE Usuario
ALTER COLUMN qt_telefone BIGINT;
--mudar pq eu n sabia que numero de telefone  n cabia em int :(
go

