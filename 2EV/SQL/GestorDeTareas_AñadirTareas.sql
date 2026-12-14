-- =========================================================================
-- 1. CREAR Y SELECCIONAR LA BASE DE DATOS DAW
-- =========================================================================
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'DAW')
BEGIN
    CREATE DATABASE DAW;
END
GO

USE DAW;
GO

-- =========================================================================
-- 2. ELIMINAR SOLO LA TABLA TAREAS SI YA EXISTE
-- =========================================================================
DROP TABLE IF EXISTS Tareas;
GO

-- =========================================================================
-- 3. CREAR LA TABLA TAREAS
-- =========================================================================
CREATE TABLE Tareas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Titulo NVARCHAR(200) NULL,
    Descripcion NVARCHAR(MAX) NULL,
    FechaApertura DATETIME2 NOT NULL DEFAULT GETDATE(),
    FechaLimite DATETIME2 NOT NULL,
    Completada BIT NOT NULL DEFAULT 0
);
GO

-- =========================================================================
-- 4. INSERTAR DATOS DE PRUEBA
-- =========================================================================

-- Aprovechando los valores automáticos (FechaApertura y Completada)
INSERT INTO Tareas (Titulo, Descripcion, FechaLimite)
VALUES 
    (
        N'Configurar proyecto en Visual Studio', 
        N'Crear solución MVC / Web API y probar conexión a la BD DAW.', 
        '2026-12-08 18:00:00'
    ),
    (
        N'Implementar CRUD de Tareas', 
        N'Crear controlador y vistas para listar, crear y completar tareas.', 
        '2026-12-12 23:59:59'
    ),
    (
        N'Estudiar consultas JOIN en SQL', 
        NULL, 
        '2026-12-15 14:00:00'
    );
GO

-- Insertar una tarea ya completada y con fecha personalizada
INSERT INTO Tareas (Titulo, Descripcion, FechaApertura, FechaLimite, Completada)
VALUES (
    N'Crear base de datos DAW', 
    N'Script inicial ejecutado en SQL Server.', 
    '2026-12-01 09:00:00', 
    '2026-12-04 12:00:00', 
    1
);
GO

-- =========================================================================
-- 5. VERIFICAR EL RESULTADO FINAL
-- =========================================================================
SELECT * FROM Tareas;
GO

