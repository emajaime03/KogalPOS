/*
===============================================================================
 KogalPOS - Movimientos de stock huérfanos
===============================================================================

 Plan de trabajo, bloque 3 (hallazgo al probar el reporte de movimientos).

 Problema:
     Quedaban ítems de movimientos de stock (pruebas de marzo de 2026) que
     apuntan a un artículo que ya no existe en Articulos (no hay FK). No se
     pueden mostrar en ningún reporte porque no tienen código ni descripción.

 Qué hace (kogalpos_business):
     - Borra los ítems cuyo artículo no existe.
     - Borra los movimientos que quedan sin ítems por ese borrado.
     Es un borrado físico a propósito: son datos corruptos, no registros de
     negocio (los borrados de negocio siguen siendo lógicos).

 Es idempotente: se puede volver a ejecutar sin efecto.

 Ejecución:
     sqlcmd -S EMA-PC -E -i sql\movimientos-huerfanos.sql
===============================================================================
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

USE kogalpos_business;
GO

BEGIN TRANSACTION;

    SELECT DISTINCT i.IdMovimientoStock
    INTO #Afectados
    FROM dbo.MovimientosItem i
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Articulos a WHERE a.IdArticulo = i.IdArticulo);

    DELETE i
    FROM dbo.MovimientosItem i
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Articulos a WHERE a.IdArticulo = i.IdArticulo);
    PRINT CONCAT('Ítems huérfanos borrados: ', @@ROWCOUNT);

    DELETE m
    FROM dbo.MovimientosStock m
    WHERE m.IdMovimientoStock IN (SELECT IdMovimientoStock FROM #Afectados)
      AND NOT EXISTS (SELECT 1 FROM dbo.MovimientosItem i WHERE i.IdMovimientoStock = m.IdMovimientoStock);
    PRINT CONCAT('Movimientos sin ítems borrados: ', @@ROWCOUNT);

    DROP TABLE #Afectados;

COMMIT TRANSACTION;
GO
