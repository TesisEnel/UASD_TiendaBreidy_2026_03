# BonaoSells

Sistema de gestión comercial y de inventario desarrollado en **.NET 10** con arquitectura en capas, API REST y clientes web (Blazor) y de escritorio (Windows Forms).

## Estructura de la solución

- **BonaoSells.API**: API REST en ASP.NET Core con Swagger para autenticación, catálogos, inventario, compras, ventas y usuarios.
- **BonaoSells.Application**: DTOs y servicios de lógica de negocio.
- **BonaoSells.Infrastructure**: Modelos de datos y contexto de Entity Framework Core (`BonaoSellsContext`) para SQL Server.
- **BonaoSells.Blazor**: Interfaz web interactiva en Blazor Server conectada a la API.
- **BonaoSells.WinForms**: Aplicación de escritorio en Windows Forms (login, menú principal, productos, categorías, usuarios, ventas, compras, métodos de pago y reportes).
- **BonaoSells.ApplicationTest**: Pruebas unitarias del proyecto.

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/)
- SQL Server (cadena de conexión `BonaoSellsConnection` configurada en `BonaoSells.API/appsettings.json`)

## Ejecución rápida

1. **Iniciar la API** (requerida por Blazor y WinForms):
   ```powershell
   dotnet run --project BonaoSells.API
   ```
   Por defecto escucha en `http://localhost:5011` (y `https://localhost:7135`).

2. **Iniciar el cliente deseado** (en otra terminal):
   - **Web (Blazor):**
     ```powershell
     dotnet run --project BonaoSells.Blazor
     ```
   - **Escritorio (WinForms):**
     ```powershell
     dotnet run --project BonaoSells.WinForms
     ```
   *(Opcional)* Puedes cambiar la URL de la API en WinForms mediante la variable de entorno `BONAOSELLS_API_URL`.

## Pruebas

```powershell
dotnet test BonaoSells.ApplicationTest
```

