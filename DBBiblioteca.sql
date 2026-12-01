-- Crea la base si no existe. El resto de scripts y la cadena de conexión usan "Biblioteca".
IF DB_ID(N'Biblioteca') IS NULL
    CREATE DATABASE Biblioteca;
GO

USE Biblioteca;
GO


CREATE TABLE dbo.Categorias (
    IdCategoria  INT IDENTITY(1,1) NOT NULL,
    Nombre       NVARCHAR(100) NOT NULL,
    Descripcion  NVARCHAR(300) NULL,
    Activo       BIT NOT NULL CONSTRAINT DF_Categorias_Activo DEFAULT 1,
    CONSTRAINT PK_Categorias PRIMARY KEY (IdCategoria),
    CONSTRAINT UQ_Categorias_Nombre UNIQUE (Nombre)
);

CREATE TABLE dbo.Usuarios (
    IdUsuario      INT IDENTITY(1,1) NOT NULL,
    NombreUsuario  NVARCHAR(50)  NOT NULL,
    ClaveHash      VARCHAR(255)  NOT NULL,
    NombreCompleto NVARCHAR(150) NOT NULL,
    Rol            VARCHAR(20)   NOT NULL,
    Activo         BIT NOT NULL CONSTRAINT DF_Usuarios_Activo DEFAULT 1,
    FechaRegistro  DATETIME2 NOT NULL CONSTRAINT DF_Usuarios_FechaRegistro DEFAULT SYSDATETIME(),
    CONSTRAINT PK_Usuarios PRIMARY KEY (IdUsuario),
    CONSTRAINT UQ_Usuarios_NombreUsuario UNIQUE (NombreUsuario)
);

CREATE TABLE dbo.Lectores (
    IdLector      INT IDENTITY(1,1) NOT NULL,
    Documento     VARCHAR(20)   NOT NULL,
    Nombres       NVARCHAR(100) NOT NULL,
    Apellidos     NVARCHAR(100) NOT NULL,
    Correo        NVARCHAR(254) NOT NULL,
    Telefono      VARCHAR(25)   NULL,
    Estado        VARCHAR(15)   NOT NULL CONSTRAINT DF_Lectores_Estado DEFAULT 'Activo',
    FechaRegistro DATETIME2     NOT NULL CONSTRAINT DF_Lectores_FechaRegistro DEFAULT SYSDATETIME(),
    CONSTRAINT PK_Lectores PRIMARY KEY (IdLector),
    CONSTRAINT UQ_Lectores_Documento UNIQUE (Documento),
    CONSTRAINT UQ_Lectores_Correo UNIQUE (Correo)
);

CREATE TABLE dbo.Libros (
    IdLibro         INT IDENTITY(1,1) NOT NULL,
    IdCategoria     INT NOT NULL,
    ISBN            VARCHAR(13)   NOT NULL,
    Titulo          NVARCHAR(200) NOT NULL,
    Autor           NVARCHAR(200) NOT NULL,
    StockTotal      INT NOT NULL CONSTRAINT DF_Libros_StockTotal DEFAULT 0,
    StockDisponible INT NOT NULL CONSTRAINT DF_Libros_StockDisponible DEFAULT 0,
    Activo          BIT NOT NULL CONSTRAINT DF_Libros_Activo DEFAULT 1,
    url_portada     NVARCHAR(500) NULL,
    CONSTRAINT PK_Libros PRIMARY KEY (IdLibro),
    CONSTRAINT UQ_Libros_ISBN UNIQUE (ISBN),
    CONSTRAINT FK_Libros_Categorias FOREIGN KEY (IdCategoria)
        REFERENCES dbo.Categorias (IdCategoria),
    CONSTRAINT CK_Libros_StockTotal CHECK (StockTotal >= 0),
    CONSTRAINT CK_Libros_StockDisponible CHECK (StockDisponible >= 0 AND StockDisponible <= StockTotal)
);

CREATE TABLE dbo.Prestamos (
    IdPrestamo          INT IDENTITY(1,1) NOT NULL,
    IdLector            INT NOT NULL,
    IdLibro             INT NOT NULL,
    IdUsuarioPrestamo   INT NOT NULL,
    IdUsuarioDevolucion INT NULL,
    FechaPrestamo       DATETIME2 NOT NULL CONSTRAINT DF_Prestamos_FechaPrestamo DEFAULT SYSDATETIME(),
    FechaVencimiento    DATETIME2 NOT NULL,
    FechaDevolucion     DATETIME2 NULL,
    Observaciones       NVARCHAR(500) NULL,
    CONSTRAINT PK_Prestamos PRIMARY KEY (IdPrestamo),
    CONSTRAINT FK_Prestamos_Lectores FOREIGN KEY (IdLector)
        REFERENCES dbo.Lectores (IdLector),
    CONSTRAINT FK_Prestamos_Libros FOREIGN KEY (IdLibro)
        REFERENCES dbo.Libros (IdLibro),
    CONSTRAINT FK_Prestamos_UsuarioPrestamo FOREIGN KEY (IdUsuarioPrestamo)
        REFERENCES dbo.Usuarios (IdUsuario),
    CONSTRAINT FK_Prestamos_UsuarioDevolucion FOREIGN KEY (IdUsuarioDevolucion)
        REFERENCES dbo.Usuarios (IdUsuario),
    CONSTRAINT CK_Prestamos_Fechas CHECK (FechaVencimiento >= FechaPrestamo)
);