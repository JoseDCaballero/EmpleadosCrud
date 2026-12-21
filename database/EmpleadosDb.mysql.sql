/* =============================================================================
   Sistema de Registro de Empleados - Script de base de datos
   Motor : MySQL 8 / TiDB Cloud
   Crea la tabla Empleados (si no existe) e inserta datos de prueba si está vacía.
   ============================================================================= */

CREATE TABLE IF NOT EXISTS Empleados
(
    Id            INT          NOT NULL AUTO_INCREMENT,
    Nombre        VARCHAR(120) NOT NULL,
    Telefono      VARCHAR(20)  NOT NULL,
    Puesto        VARCHAR(80)  NOT NULL,
    FechaIngreso  DATE         NOT NULL,

    PRIMARY KEY (Id),
    CONSTRAINT CK_Empleados_Nombre_NoVacio   CHECK (CHAR_LENGTH(TRIM(Nombre))   > 0),
    CONSTRAINT CK_Empleados_Telefono_NoVacio CHECK (CHAR_LENGTH(TRIM(Telefono)) > 0),
    CONSTRAINT CK_Empleados_Puesto_NoVacio   CHECK (CHAR_LENGTH(TRIM(Puesto))   > 0)
) DEFAULT CHARSET = utf8mb4;

/* ----------------------------- Datos de prueba ----------------------------- */
INSERT INTO Empleados (Nombre, Telefono, Puesto, FechaIngreso)
SELECT * FROM (
    SELECT 'María Fernanda López García' AS Nombre, '55 1234 5678' AS Telefono, 'Desarrolladora Backend' AS Puesto, DATE '2021-03-15' AS FechaIngreso
    UNION ALL SELECT 'Juan Carlos Martínez Ruiz',   '55 2345 6789',     'Analista de Sistemas',  DATE '2019-08-01'
    UNION ALL SELECT 'Ana Sofía Hernández Pérez',   '+52 33 3456 7890', 'Gerente de Proyectos',  DATE '2018-01-10'
    UNION ALL SELECT 'Luis Alberto Ramírez Torres', '81 4567 8901',     'Diseñador UX/UI',       DATE '2022-11-21'
    UNION ALL SELECT 'Carla Patricia Gómez Díaz',   '55 5678 9012',     'Recursos Humanos',      DATE '2023-06-05'
) AS datos
WHERE NOT EXISTS (SELECT 1 FROM Empleados);

SELECT Id, Nombre, Telefono, Puesto, FechaIngreso FROM Empleados;
