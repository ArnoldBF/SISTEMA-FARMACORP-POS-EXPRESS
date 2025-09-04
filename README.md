# Farmacorp.PosExpress

Sistema de punto de venta para Farmacorp desarrollado en .NET 9, siguiendo buenas prácticas de arquitectura y patrones de diseño.

## Tecnologías, patrones y arquitectura

-   **.NET 9**: Framework principal para el desarrollo.
-   **C#**: Lenguaje de programación.
-   **Entity Framework Core**: ORM para acceso y migración de base de datos.
-   **SQL Server**: Motor de base de datos relacional.
-   **Clean Architecture**: Separación estricta de responsabilidades en capas (Application, Domain, Infrastructure, Console), siguiendo principios de independencia y desacoplamiento.
-   **Patrón Repository**: Abstracción del acceso a datos.
-   **Patrón Unit of Work**: Gestión de transacciones y persistencia.
-   **Patrón DTO (Data Transfer Object)**: Transferencia de datos entre capas.
-   **Inyección de dependencias**: Configuración de servicios y repositorios con DI.
-   **Patrón Strategy**: Políticas de negocio configurables (modo Base/GanaMax).

## Estructura del proyecto

```
Farmacorp.PosExpress.sln
src/
  Farmacorp.PosExpress.Application/
    Abstractions/
    DTOs/
    Services/
  Farmacorp.PosExpress.Domain/
    Common/
    Entities/
    Policies/
  Farmacorp.PosExpress.Infrastructure/
    Persistence/
    Repositories/
    Services/
    UnitOfWork/
    Migrations/
  Farmacorp.PosExpress.Console/
    appsettings.json
    Program.cs
```

## Requisitos

-   .NET 9 SDK
-   SQL Server (Express, LocalDB o instancia propia)
-   Visual Studio Code o Visual Studio

## Instalación y configuración

1. **Clona el repositorio**

    ```sh
    git clone <url-del-repositorio>
    cd Farmacrop.PosExpress
    ```

2. **Configura la cadena de conexión**
   Edita el archivo `src/Farmacorp.PosExpress.Console/appsettings.json`:

    ```json
    {
        "ConnectionStrings": {
            "DefaultConnection": "Server=TU_SERVIDOR;Database=db_posExpress;User Id=TU_USUARIO;Password=TU_CONTRASENA;MultipleActiveResultSets=true;TrustServerCertificate=True;"
        },
        "Logging": {
            "LogLevel": {
                "Default": "Information"
            }
        },
        "AllowedHosts": "*"
    }
    ```

3. **Restaura paquetes y compila**

    ```sh
    dotnet restore
    dotnet build
    ```

4. **Aplica migraciones y crea la base de datos**
    ```sh
    dotnet ef database update --project src/Farmacorp.PosExpress.Infrastructure --startup-project src/Farmacorp.PosExpress.Console
    ```

## Ejecución

```sh
dotnet run --project src/Farmacorp.PosExpress.Console
```

## Uso

El menú de la consola permite:

-   Registrar productos
-   Asignar códigos de barra
-   Asignar categorías
-   Registrar ventas
-   Cambiar el modo de negocio (Base/GanaMax)

## Notas importantes

-   El usuario SQL Server debe tener permisos para crear y modificar la base de datos.
-   Si ves errores de certificado, asegúrate de tener `TrustServerCertificate=True` en la cadena de conexión.
-   Si el usuario requiere cambio de contraseña, actualízala antes de ejecutar el sistema.
-   El archivo `appsettings.json` debe estar en la carpeta `Farmacorp.PosExpress.Console` y se copiará automáticamente al directorio de salida.
