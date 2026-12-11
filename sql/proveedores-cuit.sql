/*
===============================================================================
 KogalPOS - Columna Cuit en Proveedores
===============================================================================

 Acompaña la validación de proveedores (plan de trabajo, bloque 1a, D16 y D20).

 Qué hace:

   kogalpos_business
     - Agrega la columna  Proveedores.Cuit  nvarchar(11) NULL  al final de la
       tabla. ProveedorMapper la lee por posición (índice 5, después de
       Celular), así que tiene que quedar última.

 Por qué es nullable:
     - El CUIT es obligatorio, pero eso lo controlan ProveedoresBLL y el ABM.
       La columna admite NULL sólo para que el ALTER no falle con los
       proveedores que ya existen. Al editarlos, el sistema exige cargar el
       CUIT.
     - Se guarda como 11 dígitos, sin guiones.
     - No lleva índice único: la unicidad se valida en ProveedoresBLL, igual
       que el email.

 Es idempotente: se puede volver a ejecutar sin error aunque ya se haya
 corrido antes.

 Ejecución:
     sqlcmd -S EMA-PC -E -i sql\proveedores-cuit.sql

 IMPORTANTE: hacer un backup antes.
===============================================================================
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

USE kogalpos_business;
GO

PRINT '--- kogalpos_business ---';

IF COL_LENGTH('dbo.Proveedores', 'Cuit') IS NULL
BEGIN
    ALTER TABLE dbo.Proveedores ADD Cuit nvarchar(11) NULL;
    PRINT '  Columna Proveedores.Cuit agregada.';
END
ELSE
    PRINT '  Proveedores.Cuit ya existia: sin cambios.';
GO


/* ========================================================================= */
/*  Verificación                                                             */
/* ========================================================================= */
SELECT  Columna   = c.name,
        Posicion  = c.column_id,
        Tipo      = TYPE_NAME(c.user_type_id),
        Largo     = c.max_length / 2,
        Nullable  = c.is_nullable
FROM sys.columns AS c
WHERE c.object_id = OBJECT_ID('dbo.Proveedores')
ORDER BY c.column_id;
GO
