/*
===============================================================================
 KogalPOS - Corrección del Estado de movimientos de stock
===============================================================================

 Plan de trabajo, bloque 3 (hallazgo al diseñar el reporte de movimientos).

 Problema:
     El ABM de ajustes de stock armaba el movimiento sin Estado y
     AjustesStockBLL.Insertar lo guardaba tal cual: los ajustes quedaban con
     Estado = 0, un valor que no existe en E_Estados (1 = Activo, 2 = Inactivo).
     El código ya está corregido (todo ajuste nuevo nace Activo).

 Qué hace (kogalpos_business):
     - Pasa a Activo (1) todo movimiento con Estado distinto de 1 y 2.
       Es Activo porque al insertarse el movimiento ya se aplicó sobre
       Articulos.StockActual.

 Es idempotente: se puede volver a ejecutar sin efecto.

 Ejecución:
     sqlcmd -S EMA-PC -E -i sql\movimientos-estado.sql
===============================================================================
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

USE kogalpos_business;
GO

BEGIN TRANSACTION;

    UPDATE dbo.MovimientosStock
    SET Estado = 1
    WHERE Estado NOT IN (1, 2);

    PRINT CONCAT('Movimientos corregidos: ', @@ROWCOUNT);

COMMIT TRANSACTION;
GO
