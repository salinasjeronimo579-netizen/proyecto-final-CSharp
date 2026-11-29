# Datos de ejemplo de Biblioteca

Ejecutar desde la raíz del proyecto:

```bash
dotnet run --project seeder/Seeder.csproj
```

Necesita SQL Server iniciado, la base Biblioteca y los procedimientos de SPBiblioteca.sql instalados. Lee la conexión de Presentacion/appsettings.json, después appsettings.Local.json si existe y finalmente la variable ConnectionStrings__nombreBD si está definida. No crea ni cambia la conexión.

## Registros

- 5 categorías: Literatura, Ciencia, Historia, Tecnología y Arte (reutiliza las existentes).
- 5 usuarios nuevos: seed_admin_ana y seed_admin_luis (Administrador); seed_biblio_maria, seed_biblio_carlos y seed_biblio_sofia (Bibliotecario).
- 5 lectores ficticios, con documentos SEED-1001 a SEED-1005 y correos example.com.
- 5 libros ficticios, con ISBN de ejemplo y stock inicial de 6, 5, 4, 8 y 3 unidades.
- 5 préstamos: 2 devueltos y 3 pendientes, con vencimiento a 14 días de la ejecución.

El seeder agrega datos; no elimina los existentes. Puede ejecutarse otra vez sin duplicar los registros ni cambiar las contraseñas. Tampoco vuelve a abrir préstamos ya devueltos. No reactiva automáticamente registros que se hayan desactivado manualmente.

## Archivos

- Program.cs genera una contraseña aleatoria por cuenta, crea el hash con la misma biblioteca BCrypt.Net del proyecto y ejecuta el SQL con parámetros.
- PoblarBiblioteca.sql inserta mediante los procedimientos existentes, resuelve las claves foráneas por sus datos únicos y confirma todos los cambios en una transacción. Si falla, revierte la ejecución.
- credenciales.local.txt contiene usuario, rol y contraseña de las cuentas creadas. Se genera localmente, no se incluye en Git y no se sobrescribe al repetir la carga.

Los roles están en Usuarios.Rol; este esquema no tiene una tabla maestra de roles. Solo se usan Administrador y Bibliotecario. Los estados también son campos de las entidades, no tablas maestras adicionales.
