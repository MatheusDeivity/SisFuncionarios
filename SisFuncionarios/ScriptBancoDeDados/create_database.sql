IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'SisFuncionariosDB')
    CREATE DATABASE [SisFuncionariosDB];
GO

USE [SisFuncionariosDB];
GO

IF OBJECT_ID('[dbo].[__EFMigrationsHistory]', 'U') IS NULL
    CREATE TABLE [dbo].[__EFMigrationsHistory](
        [MigrationId] NVARCHAR(150) NOT NULL,
        [ProductVersion] NVARCHAR(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY CLUSTERED ([MigrationId] ASC)
    );
GO

IF OBJECT_ID('[dbo].[Profissionais]', 'U') IS NULL
    CREATE TABLE [dbo].[Profissionais](
        [Id] INT IDENTITY(1,1) NOT NULL,
        [NomeCompleto] NVARCHAR(200) NOT NULL,
        [Telefone] NVARCHAR(20) NOT NULL,
        [RG] NVARCHAR(20) NOT NULL,
        [Endereco] NVARCHAR(255) NOT NULL,
        [Salario] DECIMAL(18,2) NOT NULL,
        CONSTRAINT [PK_Profissionais] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
GO