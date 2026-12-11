/*
===============================================================================
 KogalPOS - Limpieza de columnas sin uso
===============================================================================

 Plan de trabajo, bloque 1b, decisión D6.

 Qué hace (kogalpos_business):
     - Borra la FK de Articulos hacia Categorias (se busca por columna, no por
       nombre; hoy es FK_Articulos_Categorias).
     - Borra las columnas  Articulos.IdCategoria  y  Articulos.RutaImagen.
     - Borra la tabla  Categorias.
     - Borra la columna  Clientes.FechaNacimiento.

 Verificado el 11/12/2026: ninguna tiene datos y ningún código las usa. Son
 las últimas columnas de cada tabla, así que los mappers (que leen por
 posición) no cambian. Clientes.IdListaPrecio NO se borra (D12).

 Es idempotente: se puede volver a ejecutar sin error.

 Ejecución:
     sqlcmd -S EMA-PC -E -i sql\limpieza-columnas.sql

 IMPORTANTE: hacer un backup antes. El borrado es físico e irreversible.
===============================================================================
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

USE kogalpos_business;
GO

BEGIN TRANSACTION;

    PRINT '--- kogalpos_business ---';

    /* FK de Articulos.IdCategoria (y cualquier otra que apunte a Categorias). */
    DECLARE @sql nvarchar(max) = N'';

    SELECT @sql = @sql + N'ALTER TABLE ' + QUOTENAME(SCHEMA_NAME(t.schema_id)) + N'.' + QUOTENAME(t.name)
                       + N' DROP CONSTRAINT ' + QUOTENAME(fk.name) + N';' + CHAR(13) + CHAR(10)
    FROM sys.foreign_keys AS fk
    JOIN sys.tables AS t ON t.object_id = fk.parent_object_id
    WHERE fk.referenced_object_id = OBJECT_ID('dbo.Categorias')
       OR EXISTS (SELECT 1 FROM sys.foreign_key_columns AS fc
                  WHERE fc.constraint_object_id = fk.object_id
                    AND fc.parent_object_id = OBJECT_ID('dbo.Articulos')
                    AND COL_NAME(fc.parent_object_id, fc.parent_column_id) = 'IdCategoria');

    IF @sql <> N''
    BEGIN
        EXEC sys.sp_executesql @sql;
        PRINT '  FK hacia Categorias eliminadas.';
    END

    IF COL_LENGTH('dbo.Articulos', 'IdCategoria') IS NOT NULL
    BEGIN
        ALTER TABLE dbo.Articulos DROP COLUMN IdCategoria;
        PRINT '  Columna Articulos.IdCategoria eliminada.';
    END

    IF COL_LENGTH('dbo.Articulos', 'RutaImagen') IS NOT NULL
    BEGIN
        ALTER TABLE dbo.Articulos DROP COLUMN RutaImagen;
        PRINT '  Columna Articulos.RutaImagen eliminada.';
    END

    IF OBJECT_ID('dbo.Categorias', 'U') IS NOT NULL
    BEGIN
        DROP TABLE dbo.Categorias;
        PRINT '  Tabla Categorias eliminada.';
    END

    IF COL_LENGTH('dbo.Clientes', 'FechaNacimiento') IS NOT NULL
    BEGIN
        ALTER TABLE dbo.Clientes DROP COLUMN FechaNacimiento;
        PRINT '  Columna Clientes.FechaNacimiento eliminada.';
    END

COMMIT TRANSACTION;
GO


/* ========================================================================= */
/*  Verificación                                                             */
/* ========================================================================= */
SELECT  Tabla    = OBJECT_NAME(c.object_id),
        Columna  = c.name,
        Posicion = c.column_id
FROM sys.columns AS c
WHERE c.object_id IN (OBJECT_ID('dbo.Articulos'), OBJECT_ID('dbo.Clientes'))
ORDER BY Tabla, c.column_id;

IF OBJECT_ID('dbo.Categorias', 'U') IS NULL
    PRINT '  OK - la tabla Categorias no existe.';
GO
