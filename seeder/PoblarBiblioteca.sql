-- Datos ficticios para probar Biblioteca. Ejecutar mediante Seeder.csproj.
-- Los hashes bcrypt se reciben como parámetros; no hay contraseñas en este archivo.
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;
    -- Evita dos ejecuciones simultáneas del seeder.
    DECLARE @Bloqueo INT;
    EXEC @Bloqueo = sys.sp_getapplock @Resource = N'BibliotecaSeeder',
        @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 10000;
    IF @Bloqueo < 0
        THROW 50100, 'Hay otra ejecución del seeder en curso.', 1;

    DECLARE @Id INT;
    DECLARE @NuevosUsuarios TABLE (NombreUsuario NVARCHAR(50), Rol VARCHAR(20));

    -- Categorías maestras.
    IF NOT EXISTS (SELECT 1 FROM dbo.Categorias WHERE Nombre = N'Literatura')
        EXEC dbo.sp_Categorias_Insertar @Nombre = N'Literatura', @Descripcion = N'Novelas, cuentos y poesía.', @IdCategoria = @Id OUTPUT;

    IF NOT EXISTS (SELECT 1 FROM dbo.Categorias WHERE Nombre = N'Ciencia')
        EXEC dbo.sp_Categorias_Insertar @Nombre = N'Ciencia', @Descripcion = N'Ciencias naturales y experimentales.', @IdCategoria = @Id OUTPUT;

    IF NOT EXISTS (SELECT 1 FROM dbo.Categorias WHERE Nombre = N'Historia')
        EXEC dbo.sp_Categorias_Insertar @Nombre = N'Historia', @Descripcion = N'Historia y biografías.', @IdCategoria = @Id OUTPUT;

    IF NOT EXISTS (SELECT 1 FROM dbo.Categorias WHERE Nombre = N'Tecnología')
        EXEC dbo.sp_Categorias_Insertar @Nombre = N'Tecnología', @Descripcion = N'Informática y programación.', @IdCategoria = @Id OUTPUT;

    IF NOT EXISTS (SELECT 1 FROM dbo.Categorias WHERE Nombre = N'Arte')
        EXEC dbo.sp_Categorias_Insertar @Nombre = N'Arte', @Descripcion = N'Artes plásticas y música.', @IdCategoria = @Id OUTPUT;

    -- Usuarios: únicamente Administrador y Bibliotecario. No se alteran cuentas existentes.
    IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE NombreUsuario = N'seed_admin_ana')
    BEGIN
        EXEC dbo.sp_Usuarios_Insertar @NombreUsuario = N'seed_admin_ana', @ClaveHash = @Hash1,
            @NombreCompleto = N'Ana Torres', @Rol = 'Administrador', @IdUsuario = @Id OUTPUT;
        INSERT INTO @NuevosUsuarios VALUES (N'seed_admin_ana', 'Administrador');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE NombreUsuario = N'seed_admin_luis')
    BEGIN
        EXEC dbo.sp_Usuarios_Insertar @NombreUsuario = N'seed_admin_luis', @ClaveHash = @Hash2,
            @NombreCompleto = N'Luis Mendoza', @Rol = 'Administrador', @IdUsuario = @Id OUTPUT;
        INSERT INTO @NuevosUsuarios VALUES (N'seed_admin_luis', 'Administrador');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE NombreUsuario = N'seed_biblio_maria')
    BEGIN
        EXEC dbo.sp_Usuarios_Insertar @NombreUsuario = N'seed_biblio_maria', @ClaveHash = @Hash3,
            @NombreCompleto = N'María López', @Rol = 'Bibliotecario', @IdUsuario = @Id OUTPUT;
        INSERT INTO @NuevosUsuarios VALUES (N'seed_biblio_maria', 'Bibliotecario');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE NombreUsuario = N'seed_biblio_carlos')
    BEGIN
        EXEC dbo.sp_Usuarios_Insertar @NombreUsuario = N'seed_biblio_carlos', @ClaveHash = @Hash4,
            @NombreCompleto = N'Carlos Rojas', @Rol = 'Bibliotecario', @IdUsuario = @Id OUTPUT;
        INSERT INTO @NuevosUsuarios VALUES (N'seed_biblio_carlos', 'Bibliotecario');
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE NombreUsuario = N'seed_biblio_sofia')
    BEGIN
        EXEC dbo.sp_Usuarios_Insertar @NombreUsuario = N'seed_biblio_sofia', @ClaveHash = @Hash5,
            @NombreCompleto = N'Sofía Vargas', @Rol = 'Bibliotecario', @IdUsuario = @Id OUTPUT;
        INSERT INTO @NuevosUsuarios VALUES (N'seed_biblio_sofia', 'Bibliotecario');
    END;

    -- Lectores ficticios. example.com identifica los correos de ejemplo.
    IF NOT EXISTS (SELECT 1 FROM dbo.Lectores WHERE Documento = 'SEED-1001')
        EXEC dbo.sp_Lectores_Insertar @Documento = 'SEED-1001', @Nombres = N'Camila',
            @Apellidos = N'Castro', @Correo = N'lector.seed1@example.com',
            @Telefono = NULL, @IdLector = @Id OUTPUT;

    IF NOT EXISTS (SELECT 1 FROM dbo.Lectores WHERE Documento = 'SEED-1002')
        EXEC dbo.sp_Lectores_Insertar @Documento = 'SEED-1002', @Nombres = N'Mateo',
            @Apellidos = N'Ramírez', @Correo = N'lector.seed2@example.com',
            @Telefono = NULL, @IdLector = @Id OUTPUT;

    IF NOT EXISTS (SELECT 1 FROM dbo.Lectores WHERE Documento = 'SEED-1003')
        EXEC dbo.sp_Lectores_Insertar @Documento = 'SEED-1003', @Nombres = N'Valentina',
            @Apellidos = N'Ortiz', @Correo = N'lector.seed3@example.com',
            @Telefono = NULL, @IdLector = @Id OUTPUT;

    IF NOT EXISTS (SELECT 1 FROM dbo.Lectores WHERE Documento = 'SEED-1004')
        EXEC dbo.sp_Lectores_Insertar @Documento = 'SEED-1004', @Nombres = N'Santiago',
            @Apellidos = N'Morales', @Correo = N'lector.seed4@example.com',
            @Telefono = NULL, @IdLector = @Id OUTPUT;

    IF NOT EXISTS (SELECT 1 FROM dbo.Lectores WHERE Documento = 'SEED-1005')
        EXEC dbo.sp_Lectores_Insertar @Documento = 'SEED-1005', @Nombres = N'Isabella',
            @Apellidos = N'Díaz', @Correo = N'lector.seed5@example.com',
            @Telefono = NULL, @IdLector = @Id OUTPUT;

    -- Libros ficticios con ISBN de ejemplo. Se usa la PK real de cada categoría.
    DECLARE @IdCategoria INT;
    IF NOT EXISTS (SELECT 1 FROM dbo.Libros WHERE ISBN = '9780000001016')
    BEGIN
        SELECT @IdCategoria = IdCategoria FROM dbo.Categorias WHERE Nombre = N'Literatura';
        EXEC dbo.sp_Libros_Insertar @IdCategoria = @IdCategoria, @ISBN = '9780000001016',
            @Titulo = N'Relatos del río', @Autor = N'Elena Marín', @StockTotal = 6, @IdLibro = @Id OUTPUT;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Libros WHERE ISBN = '9780000001023')
    BEGIN
        SELECT @IdCategoria = IdCategoria FROM dbo.Categorias WHERE Nombre = N'Ciencia';
        EXEC dbo.sp_Libros_Insertar @IdCategoria = @IdCategoria, @ISBN = '9780000001023',
            @Titulo = N'Explorando la naturaleza', @Autor = N'Daniel Ruiz', @StockTotal = 5, @IdLibro = @Id OUTPUT;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Libros WHERE ISBN = '9780000001030')
    BEGIN
        SELECT @IdCategoria = IdCategoria FROM dbo.Categorias WHERE Nombre = N'Historia';
        EXEC dbo.sp_Libros_Insertar @IdCategoria = @IdCategoria, @ISBN = '9780000001030',
            @Titulo = N'Historias de nuestra ciudad', @Autor = N'Laura Peña', @StockTotal = 4, @IdLibro = @Id OUTPUT;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Libros WHERE ISBN = '9780000001047')
    BEGIN
        SELECT @IdCategoria = IdCategoria FROM dbo.Categorias WHERE Nombre = N'Tecnología';
        EXEC dbo.sp_Libros_Insertar @IdCategoria = @IdCategoria, @ISBN = '9780000001047',
            @Titulo = N'Primeros pasos en programación', @Autor = N'Andrés Gil', @StockTotal = 8, @IdLibro = @Id OUTPUT;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Libros WHERE ISBN = '9780000001054')
    BEGIN
        SELECT @IdCategoria = IdCategoria FROM dbo.Categorias WHERE Nombre = N'Arte';
        EXEC dbo.sp_Libros_Insertar @IdCategoria = @IdCategoria, @ISBN = '9780000001054',
            @Titulo = N'Colores y formas', @Autor = N'Lucía Solano', @StockTotal = 3, @IdLibro = @Id OUTPUT;
    END;

    -- Cinco préstamos, uno por lector y libro. Los dos primeros se devuelven.
    -- Si la pareja lector/libro ya tiene historial, no se crea otro préstamo.
    DECLARE @IdUsuario INT, @IdLector INT, @IdLibro INT, @IdPrestamo INT;
    SELECT @IdUsuario = IdUsuario FROM dbo.Usuarios WHERE NombreUsuario = N'seed_biblio_maria';
    SELECT @IdLector = IdLector FROM dbo.Lectores WHERE Documento = 'SEED-1001';
    SELECT @IdLibro = IdLibro FROM dbo.Libros WHERE ISBN = '9780000001016';
    IF NOT EXISTS (SELECT 1 FROM dbo.Prestamos WHERE IdLector = @IdLector AND IdLibro = @IdLibro)
    BEGIN
        EXEC dbo.sp_Prestamos_Registrar @IdLector = @IdLector, @IdLibro = @IdLibro,
            @IdUsuarioPrestamo = @IdUsuario, @DiasPrestamo = 14,
            @Observaciones = N'Préstamo de ejemplo 1 del seeder.', @IdPrestamo = @IdPrestamo OUTPUT;
        EXEC dbo.sp_Prestamos_Devolver @IdPrestamo = @IdPrestamo,
            @IdUsuarioDevolucion = @IdUsuario, @Observaciones = N'Devolución de ejemplo del seeder.';
    END;

    SELECT @IdLector = IdLector FROM dbo.Lectores WHERE Documento = 'SEED-1002';
    SELECT @IdLibro = IdLibro FROM dbo.Libros WHERE ISBN = '9780000001023';
    IF NOT EXISTS (SELECT 1 FROM dbo.Prestamos WHERE IdLector = @IdLector AND IdLibro = @IdLibro)
    BEGIN
        EXEC dbo.sp_Prestamos_Registrar @IdLector = @IdLector, @IdLibro = @IdLibro,
            @IdUsuarioPrestamo = @IdUsuario, @DiasPrestamo = 14,
            @Observaciones = N'Préstamo de ejemplo 2 del seeder.', @IdPrestamo = @IdPrestamo OUTPUT;
        EXEC dbo.sp_Prestamos_Devolver @IdPrestamo = @IdPrestamo,
            @IdUsuarioDevolucion = @IdUsuario, @Observaciones = N'Devolución de ejemplo del seeder.';
    END;

    SELECT @IdLector = IdLector FROM dbo.Lectores WHERE Documento = 'SEED-1003';
    SELECT @IdLibro = IdLibro FROM dbo.Libros WHERE ISBN = '9780000001030';
    IF NOT EXISTS (SELECT 1 FROM dbo.Prestamos WHERE IdLector = @IdLector AND IdLibro = @IdLibro)
    BEGIN
        EXEC dbo.sp_Prestamos_Registrar @IdLector = @IdLector, @IdLibro = @IdLibro,
            @IdUsuarioPrestamo = @IdUsuario, @DiasPrestamo = 14,
            @Observaciones = N'Préstamo de ejemplo 3 del seeder.', @IdPrestamo = @IdPrestamo OUTPUT;
    END;

    SELECT @IdLector = IdLector FROM dbo.Lectores WHERE Documento = 'SEED-1004';
    SELECT @IdLibro = IdLibro FROM dbo.Libros WHERE ISBN = '9780000001047';
    IF NOT EXISTS (SELECT 1 FROM dbo.Prestamos WHERE IdLector = @IdLector AND IdLibro = @IdLibro)
    BEGIN
        EXEC dbo.sp_Prestamos_Registrar @IdLector = @IdLector, @IdLibro = @IdLibro,
            @IdUsuarioPrestamo = @IdUsuario, @DiasPrestamo = 14,
            @Observaciones = N'Préstamo de ejemplo 4 del seeder.', @IdPrestamo = @IdPrestamo OUTPUT;
    END;

    SELECT @IdLector = IdLector FROM dbo.Lectores WHERE Documento = 'SEED-1005';
    SELECT @IdLibro = IdLibro FROM dbo.Libros WHERE ISBN = '9780000001054';
    IF NOT EXISTS (SELECT 1 FROM dbo.Prestamos WHERE IdLector = @IdLector AND IdLibro = @IdLibro)
    BEGIN
        EXEC dbo.sp_Prestamos_Registrar @IdLector = @IdLector, @IdLibro = @IdLibro,
            @IdUsuarioPrestamo = @IdUsuario, @DiasPrestamo = 14,
            @Observaciones = N'Préstamo de ejemplo 5 del seeder.', @IdPrestamo = @IdPrestamo OUTPUT;
    END;

    -- Comprobaciones antes de confirmar todos los cambios.
    IF EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Rol NOT IN ('Administrador', 'Bibliotecario'))
        THROW 50101, 'Hay usuarios con roles no permitidos. Revisa los registros existentes.', 1;

    IF (SELECT COUNT(*) FROM dbo.Usuarios) < 5 OR (SELECT COUNT(*) FROM dbo.Lectores) < 5
       OR (SELECT COUNT(*) FROM dbo.Libros) < 5 OR (SELECT COUNT(*) FROM dbo.Prestamos) < 5
        THROW 50102, 'No se alcanzaron cinco registros en las entidades principales.', 1;

    IF EXISTS (
        SELECT 1 FROM dbo.Libros l
        WHERE l.StockDisponible <> l.StockTotal -
            (SELECT COUNT(*) FROM dbo.Prestamos p WHERE p.IdLibro = l.IdLibro AND p.FechaDevolucion IS NULL)
    )
        THROW 50103, 'El stock disponible no coincide con los préstamos pendientes.', 1;

    COMMIT TRANSACTION;

    SELECT NombreUsuario, Rol FROM @NuevosUsuarios;
    SELECT 'Categorias' AS Tabla, COUNT(*) AS Total FROM dbo.Categorias
    UNION ALL SELECT 'Usuarios', COUNT(*) FROM dbo.Usuarios
    UNION ALL SELECT 'Lectores', COUNT(*) FROM dbo.Lectores
    UNION ALL SELECT 'Libros', COUNT(*) FROM dbo.Libros
    UNION ALL SELECT 'Prestamos', COUNT(*) FROM dbo.Prestamos;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
