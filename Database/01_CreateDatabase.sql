/* =====================================================================
   Práctica Calificada 01 - Desarrollo de Ambiente Web (ESAN)
   Pregunta 1: Diseño de base de datos - Taller Mecánico
   Motor: SQL Server (LocalDB)  |  Enfoque: Database First
   ===================================================================== */

-- Crear la base de datos si no existe
IF DB_ID('TallerMecanicoDB') IS NULL
BEGIN
    CREATE DATABASE TallerMecanicoDB;
END
GO

USE TallerMecanicoDB;
GO

/* ---------------------------------------------------------------------
   Limpieza (orden inverso por dependencias de FK) para re-ejecución
   --------------------------------------------------------------------- */
IF OBJECT_ID('dbo.OrdenServicio', 'U') IS NOT NULL DROP TABLE dbo.OrdenServicio;
IF OBJECT_ID('dbo.Vehiculo',      'U') IS NOT NULL DROP TABLE dbo.Vehiculo;
IF OBJECT_ID('dbo.Cliente',       'U') IS NOT NULL DROP TABLE dbo.Cliente;
IF OBJECT_ID('dbo.TipoServicio',  'U') IS NOT NULL DROP TABLE dbo.TipoServicio;
GO

/* ---------------------------------------------------------------------
   Tabla: TipoServicio
   --------------------------------------------------------------------- */
CREATE TABLE dbo.TipoServicio
(
    Id          INT             IDENTITY(1,1) NOT NULL,
    Nombre      NVARCHAR(100)   NOT NULL,
    PrecioBase  DECIMAL(10,2)   NOT NULL,
    CONSTRAINT PK_TipoServicio PRIMARY KEY (Id)
);
GO

/* ---------------------------------------------------------------------
   Tabla: Cliente
   --------------------------------------------------------------------- */
CREATE TABLE dbo.Cliente
(
    Id        INT            IDENTITY(1,1) NOT NULL,
    Paterno   NVARCHAR(60)   NOT NULL,
    Materno   NVARCHAR(60)   NOT NULL,
    Nombres   NVARCHAR(100)  NOT NULL,
    Correo    NVARCHAR(120)  NULL,
    Telefono  NVARCHAR(20)   NULL,
    CONSTRAINT PK_Cliente PRIMARY KEY (Id)
);
GO

/* ---------------------------------------------------------------------
   Tabla: Vehiculo  (Cliente 1 -> N Vehiculo)
   --------------------------------------------------------------------- */
CREATE TABLE dbo.Vehiculo
(
    Id         INT           IDENTITY(1,1) NOT NULL,
    Placa      NVARCHAR(10)  NOT NULL,
    Marca      NVARCHAR(50)  NOT NULL,
    Modelo     NVARCHAR(50)  NOT NULL,
    Anio       INT           NULL,
    ClienteId  INT           NOT NULL,
    CONSTRAINT PK_Vehiculo PRIMARY KEY (Id),
    CONSTRAINT FK_Vehiculo_Cliente FOREIGN KEY (ClienteId)
        REFERENCES dbo.Cliente (Id)
);
GO

/* ---------------------------------------------------------------------
   Tabla: OrdenServicio  (Vehiculo 1 -> N OrdenServicio,
                          TipoServicio 1 -> N OrdenServicio)
   --------------------------------------------------------------------- */
CREATE TABLE dbo.OrdenServicio
(
    Id                   INT            IDENTITY(1,1) NOT NULL,
    FechaIngreso         DATETIME2      NOT NULL,
    DescripcionProblema  NVARCHAR(500)  NULL,
    CostoEstimado        DECIMAL(10,2)  NULL,
    Estado               NVARCHAR(30)   NOT NULL,
    VehiculoId           INT            NOT NULL,
    TipoServicioId       INT            NOT NULL,
    CONSTRAINT PK_OrdenServicio PRIMARY KEY (Id),
    CONSTRAINT FK_OrdenServicio_Vehiculo FOREIGN KEY (VehiculoId)
        REFERENCES dbo.Vehiculo (Id),
    CONSTRAINT FK_OrdenServicio_TipoServicio FOREIGN KEY (TipoServicioId)
        REFERENCES dbo.TipoServicio (Id)
);
GO

/* ---------------------------------------------------------------------
   Datos de ejemplo (para probar los endpoints en Postman)
   --------------------------------------------------------------------- */
INSERT INTO dbo.TipoServicio (Nombre, PrecioBase) VALUES
    ('Cambio de aceite',      120.00),
    ('Alineamiento y balanceo', 80.00),
    ('Revisión de frenos',    150.00);
GO

INSERT INTO dbo.Cliente (Paterno, Materno, Nombres, Correo, Telefono) VALUES
    ('Pérez',  'Gómez',    'Juan Carlos', 'juan.perez@correo.com',  '987654321'),
    ('Rodríguez', 'Salas', 'María Elena',  'maria.salas@correo.com', '912345678');
GO

INSERT INTO dbo.Vehiculo (Placa, Marca, Modelo, Anio, ClienteId) VALUES
    ('ABC-123', 'Toyota', 'Corolla', 2018, 1),
    ('XYZ-789', 'Nissan', 'Sentra',  2020, 1),
    ('JKL-456', 'Kia',    'Rio',     2021, 2);
GO

INSERT INTO dbo.OrdenServicio
    (FechaIngreso, DescripcionProblema, CostoEstimado, Estado, VehiculoId, TipoServicioId) VALUES
    ('2026-05-20T09:30:00', 'Ruido al frenar, posible desgaste de pastillas', 180.00, 'Pendiente',  1, 3),
    ('2026-05-22T11:00:00', 'Mantenimiento preventivo de 20000 km',           120.00, 'EnProceso',  2, 1);
GO

PRINT 'Base de datos TallerMecanicoDB creada correctamente con datos de ejemplo.';
GO
