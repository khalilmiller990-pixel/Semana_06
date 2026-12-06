# Catálogo WinForms — AdventureWorks2025

Aplicación de escritorio Windows Forms para administrar categorías y subcategorías de productos de AdventureWorks. Está desarrollada en C# con .NET 10 y Entity Framework Core para SQL Server.

## Arquitectura

- `Presentacion`: formulario WinForms, validación de interfaz y mensajes al usuario.
- `Aplicacion`: casos de uso del catálogo y proyección de datos para la vista.
- `Dominio/Entidades`: entidades `ProductCategory`, `ProductSubcategory` y `Product`.
- `Infraestructura`: contexto EF Core, mapeo de tablas y fábrica de contextos.

## Requisitos y conexión

## Tecnologías

- .NET 10 para Windows
- Windows Forms
- Entity Framework Core 10
- SQL Server

Database=AdventureWorks2025;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet run --project .\Semana_06\Semana_06.csproj
```
## Funcionalidad

- Listar, crear, editar y eliminar categorías.
- Listar, crear, editar y eliminar subcategorías, asignándolas a una categoría.
- Validación de nombre requerido, confirmación antes de eliminar y mensajes ante errores de conexión o restricciones de relaciones.
- Las claves foráneas impiden eliminar categorías con subcategorías o subcategorías con productos vinculados.
<img width="886" height="561" alt="image" src="https://github.com/user-attachments/assets/9f3ef8d3-9d3a-4464-9c99-f2e23dfe277f" />
<img width="886" height="536" alt="image" src="https://github.com/user-attachments/assets/63529709-e8bb-45eb-af4a-d4b283c0cce0" />
