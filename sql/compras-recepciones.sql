/*
    Módulo de Compras y Recepciones — creación de tablas y patentes.

    IMPORTANTE: el orden de las columnas DEBE coincidir con los índices de cada Mapper
    (CompraMapper, CompraDetalleMapper, RecepcionMapper, RecepcionDetalleMapper).

    Ejecutar con:
        sqlcmd -S EMA-PC -E -i sql\compras-recepciones.sql
*/

USE kogalpos_business;
GO

CREATE TABLE Compras (
    IdCompra      UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    NroCompra     INT              NOT NULL,
    Fecha         DATETIME         NOT NULL,
    Estado        INT              NOT NULL,   -- E_EstadoCompra: 1 Pendiente, 2 Enviada, 3 Recibida, 4 Anulada
    IdProveedor   UNIQUEIDENTIFIER NOT NULL REFERENCES Proveedores(IdProveedor),
    Observaciones NVARCHAR(500)    NULL,
    Total         DECIMAL(18,2)    NOT NULL
);
GO

CREATE TABLE ComprasDetalle (
    IdCompraDetalle UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    IdCompra        UNIQUEIDENTIFIER NOT NULL REFERENCES Compras(IdCompra),
    IdArticulo      UNIQUEIDENTIFIER NOT NULL REFERENCES Articulos(IdArticulo),
    Cantidad        DECIMAL(18,2)    NOT NULL,
    PrecioUnitario  DECIMAL(18,2)    NOT NULL,
    Subtotal        DECIMAL(18,2)    NOT NULL
);
GO

CREATE TABLE Recepciones (
    IdRecepcion   UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    NroRecepcion  INT              NOT NULL,
    IdCompra      UNIQUEIDENTIFIER NOT NULL REFERENCES Compras(IdCompra),
    Fecha         DATETIME         NOT NULL,
    Estado        INT              NOT NULL,   -- E_Estados: 1 Activo, 2 Inactivo (anulada)
    Observaciones NVARCHAR(500)    NULL
);
GO

CREATE TABLE RecepcionesDetalle (
    IdRecepcionDetalle UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    IdRecepcion        UNIQUEIDENTIFIER NOT NULL REFERENCES Recepciones(IdRecepcion),
    IdArticulo         UNIQUEIDENTIFIER NOT NULL REFERENCES Articulos(IdArticulo),
    Cantidad           DECIMAL(18,2)    NOT NULL
);
GO

-- Índices de apoyo a las consultas del repositorio
CREATE INDEX IX_ComprasDetalle_IdCompra          ON ComprasDetalle(IdCompra);
CREATE INDEX IX_RecepcionesDetalle_IdRecepcion   ON RecepcionesDetalle(IdRecepcion);
CREATE INDEX IX_Recepciones_IdCompra             ON Recepciones(IdCompra);
GO


/*
    Patentes (base de servicios).
    Esquema real: Patentes(IdPatente UNIQUEIDENTIFIER, Estado INT, Descripcion, DataKey INT)
    donde DataKey es el valor numérico de E_Patentes: Compras = 21, Recepciones = 22.
*/
USE kogalpos_services;
GO

DECLARE @IdCompras     UNIQUEIDENTIFIER = NEWID();
DECLARE @IdRecepciones UNIQUEIDENTIFIER = NEWID();

INSERT INTO Patentes (IdPatente, Estado, Descripcion, DataKey)
VALUES (@IdCompras,     1, 'Compras',     21),
       (@IdRecepciones, 1, 'Recepciones', 22);
GO

-- Asignar las patentes nuevas al usuario administrador.
-- Ajustar el UserName al del usuario que corresponda.
INSERT INTO Usuarios_Patentes (IdUsuario, IdPatente)
SELECT u.IdUsuario, p.IdPatente
FROM Usuarios u
CROSS JOIN Patentes p
WHERE u.UserName = 'admin'
  AND p.DataKey IN (21, 22)
  AND NOT EXISTS (
        SELECT 1 FROM Usuarios_Patentes up
        WHERE up.IdUsuario = u.IdUsuario AND up.IdPatente = p.IdPatente
  );
GO
