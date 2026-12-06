# Catálogo WinForms — AdventureWorks2025

Aplicación Windows Forms en .NET 10 con arquitectura por capas y Entity Framework Core para SQL Server. Administra `Production.ProductCategory` y `Production.ProductSubcategory`; `Production.Product` se conserva en el modelo como tercera tabla relacionada para respetar las claves foráneas del catálogo.

## Arquitectura

- `Presentacion`: formulario WinForms, validación de interfaz y mensajes al usuario.
- `Aplicacion`: casos de uso del catálogo y proyección de datos para la vista.
- `Dominio/Entidades`: entidades `ProductCategory`, `ProductSubcategory` y `Product`.
- `Infraestructura`: contexto EF Core, mapeo de tablas y fábrica de contextos.

## Requisitos y conexión

- Windows con .NET 10 SDK y Visual Studio con la carga de trabajo de escritorio .NET.
- SQL Server o LocalDB con una base `AdventureWorks2025` que contenga las tablas `Production.ProductCategory`, `Production.ProductSubcategory` y `Production.Product` con el esquema de AdventureWorks.
- La conexión predeterminada usa `Server=(localdb)\MSSQLLocalDB;Database=AdventureWorks2025;Trusted_Connection=True;TrustServerCertificate=True;`.
- Para otro servidor, define la variable de entorno `ADVENTUREWORKS_CONNECTION_STRING` antes de abrir la aplicación. Ejemplo en PowerShell:

```powershell
$env:ADVENTUREWORKS_CONNECTION_STRING = "Server=localhost;Database=AdventureWorks2025;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet run --project .\Semana_06\Semana_06.csproj
```

La aplicación no crea ni modifica el esquema al iniciar. Si SQL Server no está disponible o faltan tablas, se informa el error en pantalla.

## Database First

El contexto y las entidades mapean el esquema existente de AdventureWorks y están preparados para regenerarse mediante reverse engineering cuando se disponga de la base de datos. Para instalar la herramienta si aún no está disponible y generar el modelo desde la base:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.0
dotnet ef dbcontext scaffold "<cadena-de-conexion>" Microsoft.EntityFrameworkCore.SqlServer --project .\Semana_06\Semana_06.csproj --context AdventureWorksContext --context-dir Infraestructura\Scaffolded --output-dir Dominio\Entidades\Scaffolded --schema Production --table ProductCategory --table ProductSubcategory --table Product --no-onconfiguring --force
```

El comando de scaffolding genera un modelo separado en las carpetas `Scaffolded` para comparar o actualizarlo sin sobrescribir la fábrica de contextos y los casos de uso. Verifica los nombres de columnas y las restricciones de la versión concreta de AdventureWorks2025 antes de sustituir las entidades usadas por la aplicación.

## Funcionalidad

- Listar, crear, editar y eliminar categorías.
- Listar, crear, editar y eliminar subcategorías, asignándolas a una categoría.
- Validación de nombre requerido, confirmación antes de eliminar y mensajes ante errores de conexión o restricciones de relaciones.
- Las claves foráneas impiden eliminar categorías con subcategorías o subcategorías con productos vinculados.
