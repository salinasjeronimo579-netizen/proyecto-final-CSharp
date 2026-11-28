USE [Biblioteca];
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;

DECLARE @IdCategoria INT;

-- Se usan los procedimientos existentes y se evitan nombres duplicados.
IF NOT EXISTS (SELECT 1 FROM dbo.Categorias WHERE Nombre = N'Literatura')
BEGIN
    EXEC dbo.sp_Categorias_Insertar
        @Nombre = N'Literatura',
        @Descripcion = N'Novelas, cuentos, poesía y otros textos literarios.',
        @IdCategoria = @IdCategoria OUTPUT;
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Categorias WHERE Nombre = N'Ciencia')
BEGIN
    EXEC dbo.sp_Categorias_Insertar
        @Nombre = N'Ciencia',
        @Descripcion = N'Ciencias naturales, física, química y biología.',
        @IdCategoria = @IdCategoria OUTPUT;
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Categorias WHERE Nombre = N'Historia')
BEGIN
    EXEC dbo.sp_Categorias_Insertar
        @Nombre = N'Historia',
        @Descripcion = N'Historia universal, nacional y biografías históricas.',
        @IdCategoria = @IdCategoria OUTPUT;
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Categorias WHERE Nombre = N'Tecnología')
BEGIN
    EXEC dbo.sp_Categorias_Insertar
        @Nombre = N'Tecnología',
        @Descripcion = N'Informática, programación y avances tecnológicos.',
        @IdCategoria = @IdCategoria OUTPUT;
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Categorias WHERE Nombre = N'Arte')
BEGIN
    EXEC dbo.sp_Categorias_Insertar
        @Nombre = N'Arte',
        @Descripcion = N'Pintura, música, escultura y otras expresiones artísticas.',
        @IdCategoria = @IdCategoria OUTPUT;
END;

COMMIT TRANSACTION;

EXEC dbo.sp_Categorias_Listar;
GO
