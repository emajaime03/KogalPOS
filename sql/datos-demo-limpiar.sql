/*
===============================================================================
 KogalPOS - Limpieza previa a la carga de datos de demostración
===============================================================================

 Se usa junto con scripts\datos-demo\cargar-datos-demo.ps1, que lo ejecuta
 antes de cargar los datos. También se puede correr solo.

 Qué hace:
     kogalpos_business
         - Vacía todas las tablas de negocio (artículos, catálogos, clientes,
           proveedores, listas de precios, ventas, comprobantes, pagos,
           compras, recepciones y movimientos de stock).
     kogalpos_services
         - Vacía la bitácora y reinicia su numerador.
         - Borra los usuarios de demostración (los terminados en @kogal.com)
           y sus asignaciones.
         - Borra la familia "Gerencia" (la crea la carga) y sus relaciones.
         Se conservan el usuario Admin, las familias Admin, Ventas, Compras e
         Inventario y todas las patentes.

 Es un borrado FÍSICO a propósito: deja la base en cero para regenerar los
 datos de prueba. Los borrados de negocio de la aplicación siguen siendo
 lógicos. Hacer un backup antes.

 Es idempotente: se puede volver a ejecutar sin efecto.

 Ejecución:
     sqlcmd -S EMA-PC -E -b -i sql\datos-demo-limpiar.sql
===============================================================================
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

USE kogalpos_business;
GO

BEGIN TRANSACTION;

    -- Hijas antes que padres (ver las FK de cada tabla).
    DELETE FROM Pagos;
    DELETE FROM Documentos;
    DELETE FROM VentasDetalle;
    DELETE FROM Ventas;
    DELETE FROM RecepcionesDetalle;
    DELETE FROM Recepciones;
    DELETE FROM ComprasDetalle;
    DELETE FROM Compras;
    DELETE FROM MovimientosItem;
    DELETE FROM MovimientosStock;
    DELETE FROM articulos_catalogos;
    DELETE FROM catalogos;
    DELETE FROM Clientes;
    DELETE FROM ListaPrecioArticulos;
    DELETE FROM ListaPrecios;
    DELETE FROM Proveedores;
    DELETE FROM Articulos;

COMMIT TRANSACTION;
PRINT 'kogalpos_business: tablas de negocio vacías.';
GO

USE kogalpos_services;
GO

BEGIN TRANSACTION;

    DECLARE @UsuariosDemo TABLE (IdUsuario UNIQUEIDENTIFIER PRIMARY KEY);
    INSERT INTO @UsuariosDemo (IdUsuario)
        SELECT IdUsuario FROM Usuarios WHERE UserName LIKE N'%@kogal.com';

    DELETE FROM Usuarios_Patentes WHERE IdUsuario IN (SELECT IdUsuario FROM @UsuariosDemo);
    DELETE FROM Usuarios_Familias WHERE IdUsuario IN (SELECT IdUsuario FROM @UsuariosDemo);
    DELETE FROM Usuarios          WHERE IdUsuario IN (SELECT IdUsuario FROM @UsuariosDemo);

    DECLARE @Gerencia TABLE (IdFamilia UNIQUEIDENTIFIER PRIMARY KEY);
    INSERT INTO @Gerencia (IdFamilia)
        SELECT IdFamilia FROM Familias WHERE Descripcion = N'Gerencia';

    DELETE FROM Usuarios_Familias WHERE IdFamilia IN (SELECT IdFamilia FROM @Gerencia);
    DELETE FROM Familias_Patentes WHERE IdFamilia IN (SELECT IdFamilia FROM @Gerencia);
    DELETE FROM Familias_Familias WHERE IdFamilia     IN (SELECT IdFamilia FROM @Gerencia)
                                     OR IdFamiliaHijo IN (SELECT IdFamilia FROM @Gerencia);
    DELETE FROM Familias          WHERE IdFamilia IN (SELECT IdFamilia FROM @Gerencia);

    DELETE FROM Bitacora;

COMMIT TRANSACTION;

DBCC CHECKIDENT ('Bitacora', RESEED, 0) WITH NO_INFOMSGS;
PRINT 'kogalpos_services: bitácora vacía, usuarios demo y familia Gerencia borrados.';
GO
