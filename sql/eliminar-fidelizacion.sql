/*
===============================================================================
 KogalPOS - Eliminación de la funcionalidad de fidelización (puntos / premios)
===============================================================================

 Acompaña la baja del módulo en el código. Deja la base alineada con el
 sistema sin fidelización.

 Qué hace:

   kogalpos_business
     - Elimina cualquier FK que apunte a las tablas de fidelización.
     - Borra las tablas  MovimientosPuntos,  Premios  y  ConfiguracionLocal.
       (ConfiguracionLocal contenía únicamente los parámetros Loyalty_*:
        monto mínimo, monto requerido, puntos otorgados, flag de activación
        y las credenciales de la API en la nube.)

   kogalpos_services
     - Borra las asignaciones de las patentes de fidelización en
       Familias_Patentes y Usuarios_Patentes.
     - Borra las patentes  Premios (DataKey 80)  y  TerminalPuntos (DataKey 81).
       Hace falta porque PatentesBLL.Sincronizar sólo inserta las patentes
       faltantes del enum, nunca borra las que sobran: sin esto seguirían
       apareciendo en la pantalla de Patentes.

 Qué NO hace:
     - La tabla Clientes no tiene columna de puntos (el saldo vivía en la nube),
       así que no hay ningún campo que quitar ahí.
     - No hay vistas, procedimientos, funciones ni triggers en ninguna de las
       dos bases, por lo que no queda nada más que limpiar.

 Es idempotente: se puede volver a ejecutar sin error aunque ya se haya
 corrido antes.

 Ejecución:
     sqlcmd -S EMA-PC -E -i sql\eliminar-fidelizacion.sql

 IMPORTANTE: hacer un backup antes. El borrado es físico e irreversible.
===============================================================================
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO


/* ========================================================================= */
/*  1) kogalpos_business - tablas de fidelización                            */
/* ========================================================================= */
USE kogalpos_business;
GO

BEGIN TRANSACTION;

    PRINT '--- kogalpos_business ---';

    /* Conteo previo. Se lee de los metadatos y no de las tablas: así el
       script sigue compilando cuando las tablas ya fueron eliminadas. */
    DECLARE @filas bigint;

    SELECT @filas = SUM(p.rows) FROM sys.partitions AS p
    WHERE p.object_id = OBJECT_ID('dbo.MovimientosPuntos') AND p.index_id IN (0, 1);
    PRINT '  MovimientosPuntos  : ' + ISNULL(CAST(@filas AS varchar(20)), '(no existe)') + ' fila(s)';

    SELECT @filas = SUM(p.rows) FROM sys.partitions AS p
    WHERE p.object_id = OBJECT_ID('dbo.Premios') AND p.index_id IN (0, 1);
    PRINT '  Premios            : ' + ISNULL(CAST(@filas AS varchar(20)), '(no existe)') + ' fila(s)';

    SELECT @filas = SUM(p.rows) FROM sys.partitions AS p
    WHERE p.object_id = OBJECT_ID('dbo.ConfiguracionLocal') AND p.index_id IN (0, 1);
    PRINT '  ConfiguracionLocal : ' + ISNULL(CAST(@filas AS varchar(20)), '(no existe)') + ' fila(s)';

    /* Baja de cualquier FK que entre o salga de las tablas a eliminar.
       Se resuelve en forma dinámica para no depender de los nombres actuales
       (hoy son FK_Movimientos_Clientes y FK_Movimientos_Premios). */
    DECLARE @sql nvarchar(max) = N'';

    SELECT @sql = @sql + N'ALTER TABLE ' + QUOTENAME(SCHEMA_NAME(t.schema_id)) + N'.' + QUOTENAME(t.name)
                       + N' DROP CONSTRAINT ' + QUOTENAME(fk.name) + N';' + CHAR(13) + CHAR(10)
    FROM sys.foreign_keys AS fk
    JOIN sys.tables       AS t ON t.object_id = fk.parent_object_id
    WHERE OBJECT_NAME(fk.parent_object_id)     IN ('MovimientosPuntos', 'Premios', 'ConfiguracionLocal')
       OR OBJECT_NAME(fk.referenced_object_id) IN ('MovimientosPuntos', 'Premios', 'ConfiguracionLocal');

    IF @sql <> N''
    BEGIN
        PRINT '  Eliminando claves foraneas:';
        PRINT @sql;
        EXEC sys.sp_executesql @sql;
    END

    /* Baja de las tablas. El orden respeta las dependencias. */
    DROP TABLE IF EXISTS dbo.MovimientosPuntos;
    DROP TABLE IF EXISTS dbo.Premios;
    DROP TABLE IF EXISTS dbo.ConfiguracionLocal;

    PRINT '  Tablas eliminadas.';

COMMIT TRANSACTION;
GO


/* ========================================================================= */
/*  2) kogalpos_services - patentes de fidelización                          */
/* ========================================================================= */
USE kogalpos_services;
GO

BEGIN TRANSACTION;

    PRINT '--- kogalpos_services ---';

    /* DataKey de E_Patentes que ya no existen en el enum:
         80 = Premios
         81 = TerminalPuntos                                                 */
    DECLARE @patentesBaja TABLE (DataKey int PRIMARY KEY);
    INSERT INTO @patentesBaja (DataKey) VALUES (80), (81);

    DECLARE @ids TABLE (IdPatente uniqueidentifier PRIMARY KEY);
    INSERT INTO @ids (IdPatente)
    SELECT p.IdPatente
    FROM dbo.Patentes AS p
    JOIN @patentesBaja AS b ON b.DataKey = p.DataKey;

    DECLARE @borradas int;

    SELECT @borradas = COUNT(*) FROM @ids;
    PRINT '  Patentes a eliminar: ' + CAST(@borradas AS varchar(20));

    /* Primero las asignaciones, para no chocar con las FK */
    DELETE fp
    FROM dbo.Familias_Patentes AS fp
    JOIN @ids AS i ON i.IdPatente = fp.IdPatente;
    SET @borradas = @@ROWCOUNT;
    PRINT '  Familias_Patentes  : ' + CAST(@borradas AS varchar(20)) + ' asignacion(es) eliminada(s)';

    DELETE up
    FROM dbo.Usuarios_Patentes AS up
    JOIN @ids AS i ON i.IdPatente = up.IdPatente;
    SET @borradas = @@ROWCOUNT;
    PRINT '  Usuarios_Patentes  : ' + CAST(@borradas AS varchar(20)) + ' asignacion(es) eliminada(s)';

    DELETE p
    FROM dbo.Patentes AS p
    JOIN @ids AS i ON i.IdPatente = p.IdPatente;
    SET @borradas = @@ROWCOUNT;
    PRINT '  Patentes           : ' + CAST(@borradas AS varchar(20)) + ' fila(s) eliminada(s)';

COMMIT TRANSACTION;
GO


/* ========================================================================= */
/*  3) Verificación                                                          */
/* ========================================================================= */
USE kogalpos_business;
GO

PRINT '--- Verificacion ---';

IF OBJECT_ID('dbo.MovimientosPuntos', 'U') IS NULL
   AND OBJECT_ID('dbo.Premios', 'U') IS NULL
   AND OBJECT_ID('dbo.ConfiguracionLocal', 'U') IS NULL
    PRINT '  OK - kogalpos_business sin tablas de fidelizacion.';
ELSE
    PRINT '  ATENCION - quedan tablas de fidelizacion en kogalpos_business.';

/* No debería quedar ninguna columna con nombre de fidelización */
SELECT  Base    = DB_NAME(),
        Tabla   = t.name,
        Columna = c.name
FROM sys.columns AS c
JOIN sys.tables  AS t ON t.object_id = c.object_id
WHERE c.name LIKE '%punto%'
   OR c.name LIKE '%premio%'
   OR c.name LIKE '%loyalty%'
   OR c.name LIKE '%fideliz%'
   OR c.name LIKE '%canje%';
GO

USE kogalpos_services;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Patentes WHERE DataKey IN (80, 81))
    PRINT '  OK - kogalpos_services sin patentes de fidelizacion.';
ELSE
    PRINT '  ATENCION - quedan patentes de fidelizacion en kogalpos_services.';

SELECT  Patente = p.Descripcion,
        p.DataKey,
        p.Estado
FROM dbo.Patentes AS p
ORDER BY p.DataKey;
GO
