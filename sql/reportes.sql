/*
===============================================================================
 KogalPOS - Reportes
===============================================================================

 Plan de trabajo, bloque 3.

 Qué hace (kogalpos_services):
     - Crea las patentes de los reportes si todavía no existen:
           80  ReporteVentas        (Ventas por Período)
           81  ReporteClientes      (Ranking de Clientes)
           82  ReporteProveedores   (Compras por Proveedor)
           83  ReporteStock         (Stock Actual y Movimientos de Stock)
     - No las asigna a nadie: quien tiene la patente  Admin  accede a todo
       (Usuario.CheckPatente), y al resto se le asignan desde Usuarios o
       Familias. La app también las crea al arrancar (PatentesBLL.Sincronizar).

 Los reportes sólo leen kogalpos_business: no crean tablas.

 Es idempotente: se puede volver a ejecutar sin error.

 Ejecución:
     sqlcmd -S EMA-PC -E -i sql\reportes.sql
===============================================================================
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

USE kogalpos_services;
GO

BEGIN TRANSACTION;

    IF NOT EXISTS (SELECT 1 FROM dbo.Patentes WHERE DataKey = 80)
    BEGIN
        INSERT INTO dbo.Patentes (IdPatente, Estado, Descripcion, DataKey) VALUES (NEWID(), 1, 'ReporteVentas', 80);
        PRINT 'Patente ReporteVentas creada.';
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Patentes WHERE DataKey = 81)
    BEGIN
        INSERT INTO dbo.Patentes (IdPatente, Estado, Descripcion, DataKey) VALUES (NEWID(), 1, 'ReporteClientes', 81);
        PRINT 'Patente ReporteClientes creada.';
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Patentes WHERE DataKey = 82)
    BEGIN
        INSERT INTO dbo.Patentes (IdPatente, Estado, Descripcion, DataKey) VALUES (NEWID(), 1, 'ReporteProveedores', 82);
        PRINT 'Patente ReporteProveedores creada.';
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Patentes WHERE DataKey = 83)
    BEGIN
        INSERT INTO dbo.Patentes (IdPatente, Estado, Descripcion, DataKey) VALUES (NEWID(), 1, 'ReporteStock', 83);
        PRINT 'Patente ReporteStock creada.';
    END

COMMIT TRANSACTION;
GO
