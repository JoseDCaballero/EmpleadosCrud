# Registro de Empleados - CRUD en .NET

Este es mi proyecto para la prueba técnica. Es una aplicación web para dar de alta, consultar, editar y eliminar empleados, hecha con ASP.NET Core MVC y SQL Server.

La parte visual es una sola página (Razor + Bootstrap), pero la vista no tiene lógica del lado del servidor: todo lo que pasa en pantalla lo maneja JavaScript, que llama a una API REST que expone el mismo proyecto.

## Con qué está hecho

- .NET 10 (usé el SDK 10.0.405)
- ASP.NET Core MVC + Web API
- ADO.NET con `MySqlConnector` 3.0.0 sobre MySQL / TiDB Cloud (consultas SQL parametrizadas, sin ORM)
- Base de datos: SQL Server 2022. El script .sql también corre en 2019, en Express y en LocalDB.
- Frontend: Bootstrap 5 y JavaScript puro. No usé React ni Angular, así que no hace falta Node.

## Cómo está organizado

Es un solo proyecto MVC, con la misma estructura que genera `dotnet new mvc`. No le agregué capas extra porque para un CRUD de una sola tabla no hacían falta:

- **Models/Empleado.cs**: el modelo con sus validaciones (campos obligatorios, largos y formato del teléfono).
- **Data/**: la interfaz `IEmpleadoRepository` y su implementación `EmpleadoRepository`, que hace las consultas con ADO.NET. Todas son parametrizadas. No usé un ORM porque para una sola tabla no hacía falta.
- **Controllers/EmpleadosApiController.cs**: la API REST.
- **Controllers/EmpleadosController.cs**: solo devuelve la vista.
- **Views/Empleados/Index.cshtml**: la página. Es solo HTML, no tiene lógica.
- **Program.cs**: aquí está toda la inyección de dependencias y la configuración de la app.

Del lado del navegador hay dos archivos en /wwwroot/js: `empleados-api.js`, que solo se encarga de las llamadas `fetch`, y `empleados.js`, que pinta la tabla, abre los modales y muestra los errores.

Si se busca, edita o elimina un Id que no existe, la API responde 404 con un mensaje claro. Cualquier otro error inesperado devuelve 500 con un mensaje genérico.

## Validaciones

Nombre, teléfono, puesto y fecha de ingreso son obligatorios. 
Un campo con puros espacios también cuenta como vacío. Además se respetan los largos de la tabla (120, 20 y 80 caracteres), y el teléfono solo acepta números, espacios, guiones, paréntesis y un `+` al inicio, con un mínimo de 7 caracteres.

Las mismas reglas se revisan en tres lugares: en el formulario antes de enviar, en la API (si algo no cumple responde 400 con el error de cada campo) y en la propia tabla, que tiene restricciones check para no aceptar cadenas vacías.

## Endpoints

```
GET    /api/empleados        lista todos
GET    /api/empleados/{id}   uno solo (404 si no existe)
POST   /api/empleados        crea (201, o 400 si hay datos inválidos)
PUT    /api/empleados/{id}   actualiza (200, 400 o 404)
DELETE /api/empleados/{id}   elimina (204 o 404)
```

Ejemplo del cuerpo para POST y PUT:

```json
{
  "nombre": "Pedro Pérez",
  "telefono": "55 1234 5678",
  "puesto": "QA",
  "fechaIngreso": "2024-02-01"
}
```

## Cómo levantarlo

Se necesita el SDK de .NET 10 y alguna instancia de SQL Server, con SSMS o `sqlcmd` para correr el script.

### 1. Crear la base de datos

Lo más fácil es usar el script. Se abre `database/EmpleadosDb.sql` en SSMS y se ejecuta con F5, o desde la terminal:

```
sqlcmd -S localhost -E -C -f 65001 -i database/EmpleadosDb.sql
```

Esto crea la base `EmpleadosDb`, la tabla `Empleados` y 5 empleados de prueba. Se puede volver a ejecutar sin problema, pero borra la tabla y la crea otra vez.

También el respaldo `EmpleadosDb.bak` está incluido. Es importante considerar que está generado en SQL Server 2022, así que en versiones anteriores no se puede restaurar y hay que usar el script. 
Para restaurarlo en SSMS: clic derecho en "Databases", luego en "Restore Database", después en "Device" y de último elegir el archivo .bak. Por T-SQL sería algo así (ajustando las rutas a la carpeta DATA de cada instalación):

```sql
RESTORE DATABASE EmpleadosDb
FROM DISK = N'C:\ruta\EmpleadosDb.bak'
WITH MOVE N'EmpleadosDb'     TO N'C:\Program Files\Microsoft SQL Server\MSSQL16.MSSQLSERVER\MSSQL\DATA\EmpleadosDb.mdf',
     MOVE N'EmpleadosDb_log' TO N'C:\Program Files\Microsoft SQL Server\MSSQL16.MSSQLSERVER\MSSQL\DATA\EmpleadosDb_log.ldf',
     REPLACE;
```

### 2. Revisar la cadena de conexión

Está en `appsettings.json`. Por defecto usa autenticación de Windows contra la instancia local:

```
Server=localhost;Database=EmpleadosDb;Trusted_Connection=True;TrustServerCertificate=True;
```

Según cómo esté instalado SQL Server, puede que haya que cambiarla:

- SQL Express: `Server=localhost\SQLEXPRESS;Database=EmpleadosDb;Trusted_Connection=True;TrustServerCertificate=True;`
- LocalDB: `Server=(localdb)\MSSQLLocalDB;Database=EmpleadosDb;Trusted_Connection=True;`
- Usuario y contraseña de SQL (por ejemplo, con Docker):
  `Server=localhost,1433;Database=EmpleadosDb;User Id=sa;Password=TU_PASSWORD;TrustServerCertificate=True;`

Si no se quiere tocar el archivo, también se puede pasar con la variable de entorno: `ConnectionStrings__DefaultConnection`.

### 3. Ejecutar

Desde la carpeta del proyecto:

```
dotnet restore
dotnet run
```

Y se abre http://localhost:5079 en el navegador. Con `dotnet run --launch-profile https` también queda disponible en https://localhost:7159.

Desde Visual Studio basta con abrir `EmpleadosCrud.csproj` y darle a la tecla F5.
