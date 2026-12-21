/* =============================================================================
   Sistema de Registro de Empleados - Script de base de datos
   Motor : Microsoft SQL Server 2019 / 2022 (compatible con Express y LocalDB)
   Crea la base de datos EmpleadosDb, la tabla Empleados e inserta datos de prueba.
   El script es re-ejecutable: elimina y recrea la tabla si ya existe.
   ============================================================================= */

IF DB_ID(N'EmpleadosDb') IS NULL
BEGIN
    CREATE DATABASE EmpleadosDb;
END
GO

USE EmpleadosDb;
GO

IF OBJECT_ID(N'dbo.Empleados', N'U') IS NOT NULL
    DROP TABLE dbo.Empleados;
GO

CREATE TABLE dbo.Empleados
(
    Id            INT IDENTITY(1,1) NOT NULL,
    Nombre        VARCHAR(120)      NOT NULL,
    Telefono      VARCHAR(20)       NOT NULL,
    Puesto        VARCHAR(80)       NOT NULL,
    FechaIngreso  DATE              NOT NULL,

    CONSTRAINT PK_Empleados PRIMARY KEY (Id),
    CONSTRAINT CK_Empleados_Nombre_NoVacio   CHECK (LEN(LTRIM(RTRIM(Nombre)))   > 0),
    CONSTRAINT CK_Empleados_Telefono_NoVacio CHECK (LEN(LTRIM(RTRIM(Telefono))) > 0),
    CONSTRAINT CK_Empleados_Puesto_NoVacio   CHECK (LEN(LTRIM(RTRIM(Puesto)))   > 0)
);
GO

/* ----------------------------- Datos de prueba ----------------------------- */
INSERT INTO dbo.Empleados (Nombre, Telefono, Puesto, FechaIngreso)
VALUES
    ('María Fernanda López García', '55 1234 5678',   'Desarrolladora Backend',  '2021-03-15'),
    ('Juan Carlos Martínez Ruiz',   '55 2345 6789',   'Analista de Sistemas',    '2019-08-01'),
    ('Ana Sofía Hernández Pérez',   '+52 33 3456 7890', 'Gerente de Proyectos',  '2018-01-10'),
    ('Luis Alberto Ramírez Torres', '81 4567 8901',   'Diseñador UX/UI',         '2022-11-21'),
    ('Carla Patricia Gómez Díaz',   '55 5678 9012',   'Recursos Humanos',        '2023-06-05');
GO

SELECT Id, Nombre, Telefono, Puesto, FechaIngreso FROM dbo.Empleados;
GO
