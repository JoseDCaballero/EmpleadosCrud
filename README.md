# Registro de Empleados - CRUD en .NET

Este es mi proyecto para la prueba técnica. Es una aplicación web para dar de alta, consultar, editar y eliminar empleados, hecha con ASP.NET Core MVC y MySQL. La base de datos está en TiDB Cloud (compatible con MySQL) y la aplicación se publica en Render con Docker.

La parte visual es una sola página (Razor + Bootstrap), pero la vista no tiene lógica del lado del servidor: todo lo que pasa en pantalla lo maneja JavaScript, que llama a una API REST que expone el mismo proyecto.

## Qué hace

- **Listar**: al abrir la página se carga la tabla con Id, nombre, teléfono, puesto y fecha de ingreso, ordenada por Id.
- **Registrar y editar**: los dos usan el mismo formulario, en una ventana modal. Al editar se vuelve a pedir el empleado a la API, para trabajar con los datos actuales.
- **Eliminar**: pide confirmación antes, con el nombre del empleado. El borrado es definitivo.
- **Avisos**: después de cada operación aparece un mensaje y se actualiza la tabla. Si otra persona ya eliminó ese empleado, avisa y recarga el listado.

La aplicación no tiene inicio de sesión: cualquiera que tenga la dirección puede ver y modificar los datos.

## Con qué está hecho

- .NET 10 (usé el SDK 10.0.405)
- ASP.NET Core MVC + Web API
- ADO.NET con `MySqlConnector` 3.0.0 (consultas SQL parametrizadas, sin ORM)
- Base de datos: TiDB Cloud. El script también corre en MySQL 8.
- Frontend: Bootstrap 5 y JavaScript puro. No usé React ni Angular, así que no hace falta Node.
- Docker para empaquetar la aplicación y Render para publicarla

## Cómo está organizado

Es un solo proyecto MVC, con la misma estructura que genera `dotnet new mvc`. No le agregué capas extra porque para un CRUD de una sola tabla no hacían falta:

- **Models/Empleado.cs**: el modelo con sus validaciones (campos obligatorios, largos y formato del teléfono).
- **Data/**: la interfaz `IEmpleadoRepository` y su implementación `EmpleadoRepository`, que hace las consultas con ADO.NET. Todas son parametrizadas. No usé un ORM porque para una sola tabla no hacía falta.
- **Controllers/EmpleadosApiController.cs**: la API REST.
- **Controllers/EmpleadosController.cs**: solo devuelve la vista.
- **Views/Empleados/Index.cshtml**: la página. Es solo HTML, no tiene lógica.
- **Program.cs**: aquí está toda la inyección de dependencias y la configuración de la app, incluido lo necesario para funcionar detrás del proxy HTTPS de Render.
- **database/EmpleadosDb.mysql.sql**: el script que crea la tabla y los datos de prueba.
- **Dockerfile** y **.dockerignore**: la imagen de la aplicación.
- **render.yaml**: la configuración del servicio en Render.

En `database/` también siguen `EmpleadosDb.sql` y `EmpleadosDb.bak`, de la primera versión, que usaba SQL Server. La aplicación actual ya no los usa.

Del lado del navegador hay dos archivos en /wwwroot/js: `empleados-api.js`, que solo se encarga de las llamadas `fetch`, y `empleados.js`, que pinta la tabla, abre los modales y muestra los errores.

Si se busca, edita o elimina un Id que no existe, la API responde 404 con un mensaje claro. Cualquier otro error inesperado devuelve 500 con un mensaje genérico.

## Validaciones

Nombre, teléfono, puesto y fecha de ingreso son obligatorios. 
Un campo con puros espacios también cuenta como vacío. Además se respetan los largos de la tabla (120, 20 y 80 caracteres), y el teléfono solo acepta números, espacios, guiones, paréntesis y un `+` al inicio, con un mínimo de 7 caracteres.

Las mismas reglas se revisan en el formulario antes de enviar y en la API, que responde 400 con el error de cada campo si algo no cumple. La tabla además limita los largos y no acepta nulos.

El script también define restricciones check para no aceptar cadenas vacías. MySQL 8 las aplica, pero TiDB las ignora si la variable `tidb_enable_check_constraint` está apagada, que es como está en la base que uso. Ahí esa regla depende de la API.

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

Se necesita el SDK de .NET 10 y una base MySQL 8 o TiDB Cloud.

### 1. Crear la base de datos

El script `database/EmpleadosDb.mysql.sql` crea la tabla `Empleados` y 5 empleados de prueba. Se puede volver a ejecutar sin problema: no borra nada y solo inserta los datos si la tabla está vacía. No crea la base, así que hay que ejecutarlo sobre una que ya exista.

En TiDB los Id nuevos pueden dar saltos (por ejemplo, pasar del 5 al 30001). Es normal, porque los reserva por bloques.

**Con MySQL en Docker:**

```
docker run -d --name empleados-mysql -e MYSQL_ROOT_PASSWORD=TU_PASSWORD -e MYSQL_DATABASE=EmpleadosDb -p 3306:3306 mysql:8
docker cp database/EmpleadosDb.mysql.sql empleados-mysql:/tmp/empleados.sql
docker exec empleados-mysql mysql -uroot -pTU_PASSWORD --default-character-set=utf8mb4 EmpleadosDb -e "source /tmp/empleados.sql"
```

MySQL tarda unos segundos en arrancar la primera vez. Si el último comando no logra conectarse, hay que esperar un poco y repetirlo.

**Con TiDB Cloud:** se elige la base y se ejecuta el contenido del script en el SQL Editor de su consola, o desde cualquier cliente de MySQL.

### 2. Configurar la cadena de conexión

La de `appsettings.json` es solo una plantilla, con `USUARIO` y `CLAVE` en lugar de los datos reales. Para trabajar en local hay que crear `appsettings.Development.json` en la raíz del proyecto. Ese archivo está en el `.gitignore` para no subir la contraseña:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=EmpleadosDb;User ID=root;Password=TU_PASSWORD;"
  }
}
```

Para TiDB Cloud la cadena lleva el puerto 4000 y TLS:

```
Server=TU_HOST;Port=4000;Database=TU_BASE;User ID=TU_USUARIO;Password=TU_PASSWORD;SslMode=VerifyFull;
```

TiDB Cloud también da la conexión como URL (`mysql://...`), pero ese formato no sirve aquí y hay que pasarlo al de arriba.

Si no se quiere crear el archivo, también se puede pasar con la variable de entorno `ConnectionStrings__DefaultConnection` (con doble guion bajo).

### 3. Ejecutar

Desde la carpeta del proyecto:

```
dotnet restore
dotnet run
```

Y se abre http://localhost:5079 en el navegador. Con `dotnet run --launch-profile https` también queda disponible en https://localhost:7159.

Desde Visual Studio basta con abrir `EmpleadosCrud.csproj` y darle a la tecla F5.

## Con Docker

La imagen no incluye `appsettings.Development.json`, así que la cadena de conexión se pasa como variable de entorno:

```
docker build -t empleadoscrud .
docker run -p 8080:8080 -e "ConnectionStrings__DefaultConnection=TU_CADENA" empleadoscrud
```

Y se abre http://localhost:8080. Si la base está en la misma máquina, en la cadena hay que poner `Server=host.docker.internal` en lugar de `localhost` (con Docker Desktop), porque dentro del contenedor `localhost` es el propio contenedor.

## Publicar en Render

El archivo `render.yaml` ya describe el servicio: usa el `Dockerfile`, el plan gratuito y la región Virginia.

1. En Render, ir a **New > Blueprint** y elegir el repositorio.
2. Cuando lo pida, escribir el valor de `ConnectionStrings__DefaultConnection`. No está en `render.yaml` porque es secreto.
3. Aplicar el Blueprint.

Después de eso, cada push a `main` vuelve a desplegar la aplicación automáticamente.

En el plan gratuito el servicio se duerme cuando pasa un rato sin visitas, así que la primera carga puede tardar cerca de un minuto.
