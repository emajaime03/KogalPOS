/*
===============================================================================
 KogalPOS - Bitácora
===============================================================================

 Plan de trabajo, bloque 2.

 Qué hace (kogalpos_services):
     - Crea la tabla  Bitacora  (actividad de los usuarios: ingresos, cierres
       de sesión, altas, modificaciones, bajas, restauraciones, ventas,
       compras, recepciones, ajustes de stock, backup y restore).
     - Crea el índice  IX_Bitacora_Fecha  para los filtros de la pantalla.
     - Crea la patente  Bitacora  (DataKey = 2) si todavía no existe. No se
       asigna a nadie: quien tiene la patente  Admin  accede a todo
       (Usuario.CheckPatente), y al resto se le asigna desde Usuarios o Familias.

 Notas:
     - El orden de las columnas es el que espera BitacoraMapper.
     - Modulo y Accion guardan los enums E_ModulosBitacora y
       E_AccionesBitacora. Nivel guarda System.Diagnostics.TraceLevel
       (1 = Error, 2 = Advertencia, 3 = Información).
     - Usuario es texto, sin FK: en un login fallido el nombre puede no
       existir, y se conserva el nombre que tenía el usuario al operar.
     - La bitácora sólo recibe inserciones: no tiene columna Estado.
     - Los errores técnicos y las excepciones NO van acá: siguen en el log .txt.

 Es idempotente: se puede volver a ejecutar sin error.

 Ejecución:
     sqlcmd -S EMA-PC -E -i sql\bitacora.sql
===============================================================================
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

USE kogalpos_services;
GO

BEGIN TRANSACTION;

    PRINT '--- kogalpos_services ---';

    IF OBJECT_ID(N'dbo.Bitacora', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.Bitacora (
            IdBitacora BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Bitacora PRIMARY KEY,
            Fecha      DATETIME2(0)   NOT NULL CONSTRAINT DF_Bitacora_Fecha DEFAULT (SYSDATETIME()),
            Usuario    VARCHAR(100)   NOT NULL,
            Modulo     INT            NOT NULL,
            Accion     INT            NOT NULL,
            Nivel      INT            NOT NULL,
            Detalle    NVARCHAR(1000) NOT NULL
        );
        PRINT 'Tabla Bitacora creada.';
    END
    ELSE
        PRINT 'La tabla Bitacora ya existía.';

    IF NOT EXISTS (SELECT 1 FROM sys.indexes
                   WHERE name = N'IX_Bitacora_Fecha' AND object_id = OBJECT_ID(N'dbo.Bitacora'))
    BEGIN
        CREATE NONCLUSTERED INDEX IX_Bitacora_Fecha ON dbo.Bitacora (Fecha DESC);
        PRINT 'Índice IX_Bitacora_Fecha creado.';
    END

    /* Patente Bitacora (la app también la crea al arrancar, en PatentesBLL.Sincronizar). */
    IF NOT EXISTS (SELECT 1 FROM dbo.Patentes WHERE DataKey = 2)
    BEGIN
        INSERT INTO dbo.Patentes (IdPatente, Estado, Descripcion, DataKey)
        VALUES (NEWID(), 1, 'Bitacora', 2);
        PRINT 'Patente Bitacora creada.';
    END

COMMIT TRANSACTION;
GO
