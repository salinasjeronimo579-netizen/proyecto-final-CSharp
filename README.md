# Booker · Gestión bibliotecaria

Booker es una aplicación web en C# (.NET 10, Blazor Server) para el personal de una biblioteca. Permite administrar el catálogo de libros y sus categorías, registrar lectores y controlar préstamos y devoluciones. El inventario se actualiza en cada movimiento.

Es un sistema interno: solo inician sesión los **administradores** y los **bibliotecarios**. Los lectores se registran como datos y no tienen acceso a la aplicación.

Proyecto final del programa Análisis y Desarrollo de Software (SENA, ficha 3412760), realizado por Jerónimo Salinas Guerra.

## Funcionalidades

| Módulo | Qué permite |
| --- | --- |
| Inicio de sesión | Autenticación con contraseña cifrada (BCrypt) y bloqueo de 5 minutos tras 3 intentos fallidos. La sesión dura 2 horas y se revalida cada 30 segundos. |
| Catálogo (Inicio) | Consultar libros por título y categoría, con la disponibilidad de cada uno. |
| Inventario | Registrar, editar, retirar y reactivar libros (el retiro es lógico y pide confirmación). No deja un stock menor a los ejemplares prestados ni retirar un libro con préstamos activos. Filtro por categoría. |
| Categorías | Crear, editar, activar y desactivar categorías. |
| Lectores | Registrar lectores y editar sus datos o su estado (Activo, Suspendido, Inactivo). |
| Préstamos | Registrar préstamos y devoluciones. Los préstamos se agrupan en Vencidos, Vencen esta semana, Al día y Devueltos. |
| Usuarios | Crear usuarios del sistema y cambiar su rol, estado o contraseña. |
| Manual de usuario | Página pública `/manual` con la explicación de cada sección y capturas. Se abre desde el botón del libro abierto, en la esquina inferior derecha de todas las páginas. |

### Permisos por rol

| Pantalla | Administrador | Bibliotecario |
| --- | :---: | :---: |
| Catálogo, Inventario, Categorías, Préstamos | ✔ | ✔ |
| Registrar lector | ✔ | ✔ |
| Usuarios y edición de lectores (`/admin`) | ✔ | ✘ |

### Reglas de préstamo

Las valida el procedimiento `sp_Prestamos_Registrar` dentro de una transacción:

- El lector debe estar **Activo** y el libro debe estar activo y tener ejemplares disponibles.
- Máximo **3 préstamos pendientes** por lector.
- Un lector con préstamos **vencidos** no puede pedir otro libro.
- Un lector no puede tener **dos ejemplares del mismo libro** a la vez.
- Cada préstamo descuenta un ejemplar disponible y cada devolución lo repone.

## Tecnologías

| Elemento | Versión |
| --- | --- |
| .NET SDK / C# | 10.0 (`net10.0`, probado con SDK 10.0.404) |
| Interfaz | Blazor Server (componentes interactivos en el servidor) |
| Base de datos | SQL Server 2022 |
| Acceso a datos | Microsoft.Data.SqlClient 7.1.2 y procedimientos almacenados |
| Contraseñas | BCrypt.Net-Next 4.2.0 |
| Alertas | SweetAlert2 11 (CDN) |
| Tipografías | Cormorant Garamond y Source Sans 3 (Google Fonts) |

## Arquitectura

La solución `Biblioteca.slnx` tiene cuatro proyectos. Las dependencias van en un solo sentido: **Presentacion → CReglas → CDatos → CEntidades**.

| Proyecto | Responsabilidad | Clases principales |
| --- | --- | --- |
| `CEntidades` | Modelos del dominio | `CECategorias`, `CELibros`, `CELectores`, `CEPrestamos`, `CEUsuarios` |
| `CDatos` | Conexión y llamadas a procedimientos almacenados con `SqlParameter` | `Cconexion`, `CDCategorias`, `CDLibros`, `CDLectores`, `CDPrestamos`, `CDUsuarios` |
| `CReglas` | Validaciones y reglas del negocio | `CRegCategorias`, `CRegLibros`, `CRegLectores`, `CRegPrestamos`, `CRegUsuarios`, `CRegLogin` |
| `Presentacion` | Interfaz web Blazor, autenticación por cookies y autorización por rol | `Components/Pages/*.razor`, `Seguridad/SesionUsuarios.cs`, `Program.cs` |

```
Proyecto Final/
├── Biblioteca.slnx
├── CEntidades/  CDatos/  CReglas/  Presentacion/
│   └── Presentacion/wwwroot/css/   estilos: tokens, base, layout, components, pages, animations
├── Scripts DB/                     scripts SQL (tablas, procedimientos, migraciones y datos)
├── seeder/                         carga de datos de ejemplo y usuarios de prueba
└── docs/evidencias/                capturas de las pruebas funcionales (CP01 a CP12)
```

## Instalación y ejecución

### 1. Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- SQL Server 2022 (local o en Docker) y una herramienta para ejecutar scripts: `sqlcmd`, Azure Data Studio o SSMS.

Para levantar SQL Server con Docker:

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<tu contraseña>" -p 1433:1433 --name sqlserver -d mcr.microsoft.com/mssql/server:2022-latest
```

### 2. Crear la base de datos

Ejecuta los scripts de `Scripts DB/` **en este orden**:

| Orden | Script | Qué hace |
| --- | --- | --- |
| 1 | `DBBiblioteca.sql` | Crea la base `Biblioteca` (si no existe) y sus 5 tablas. |
| 2 | `SPBiblioteca.sql` | Crea los procedimientos almacenados. |
| 3 | `DatosCategorias.sql` *(opcional)* | Agrega categorías de ejemplo. |

```bash
sqlcmd -S localhost -U sa -P "<tu contraseña>" -C -b -i "Scripts DB/DBBiblioteca.sql"
sqlcmd -S localhost -U sa -P "<tu contraseña>" -C -b -i "Scripts DB/SPBiblioteca.sql"
```

Los scripts `ActualizarPortadasLibros.sql`, `ActualizarPrestamos.sql` y `DatosPortadasPrueba.sql` solo sirven para **actualizar bases creadas con versiones anteriores**. En una instalación nueva no hacen falta.

### 3. Configurar la conexión

`Presentacion/appsettings.json` trae una cadena de conexión de ejemplo, sin la contraseña real. Crea `Presentacion/appsettings.Local.json` con tus datos. Git ignora este archivo y la aplicación lo carga en el entorno de desarrollo:

```json
{
  "ConnectionStrings": {
    "nombreBD": "Server=localhost;Database=Biblioteca;User Id=sa;Password=<tu contraseña>;TrustServerCertificate=True"
  }
}
```

También puedes definir la variable de entorno `ConnectionStrings__nombreBD`.

### 4. Cargar datos y usuarios de prueba

La aplicación no trae usuarios precargados. El seeder crea 2 administradores, 3 bibliotecarios, 5 lectores, 5 libros y 5 préstamos de ejemplo:

```bash
dotnet run --project seeder/Seeder.csproj
```

Las contraseñas generadas quedan en `seeder/credenciales.local.txt`, que Git ignora. Los detalles están en [`seeder/README.md`](seeder/README.md).

### 5. Ejecutar

```bash
dotnet run --project Presentacion/Presentacion.csproj --launch-profile http
```

Abre http://localhost:5245 e inicia sesión con un usuario del paso anterior.

## Manual de usuario

El manual está dentro de la aplicación, en `/manual`, y no requiere iniciar sesión. Explica cómo entrar y salir, los permisos de cada rol, el catálogo, el inventario, las categorías, los préstamos y devoluciones, los lectores, los usuarios y los mensajes frecuentes.

- Página: `Presentacion/Components/Pages/Manual.razor`
- Capturas: `Presentacion/wwwroot/media/manual/`. Se tomaron con Playwright sobre la aplicación en marcha y con los datos del seeder. Si cambia la interfaz, hay que volver a tomarlas.

## Pruebas

Las pruebas funcionales (CP01 a CP12) cubren los requisitos RF01 a RF09: inicio de sesión, bloqueo por intentos, restricción por rol, validaciones de usuarios, lectores y stock, y el ciclo completo de préstamo y devolución. Se ejecutaron sobre la aplicación en marcha con los datos del seeder. Las capturas están en [`docs/evidencias/`](docs/evidencias/) y el registro detallado de cada caso está en el informe del proyecto.

## Autor

**Jerónimo Salinas Guerra** · Análisis y Desarrollo de Software, SENA, Centro de Tecnología y Manufactura Avanzada, 2026.
