using DAL.Contracts;
using Domain.DTOs.Reportes;
using Domain.Enums;
using Services.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAL.Implementations.SqlServer
{
    /// <summary>
    /// Consultas de los reportes sobre kogalpos_business. Sólo lectura.
    /// Las columnas se leen por nombre: las filas no son tablas y no tienen mapper.
    /// </summary>
    public sealed class ReportesRepository : BusinessRepository, IReportesRepository
    {
        public ReportesRepository(SqlConnection context, SqlTransaction transaction)
            : base(context, transaction)
        {
        }

        #region "VENTAS POR PERIODO"
        public List<FilaReporteVentas> Ventas(DateTime desde, DateTime hasta, Guid? idCliente, Guid? idArticulo, E_EstadoVenta estado)
        {
            const string query = @"
                SELECT v.NroVenta, v.Fecha, c.Descripcion AS Cliente, v.Estado, v.Descuento, v.Total
                FROM Ventas v
                LEFT JOIN Clientes c ON c.IdCliente = v.IdCliente
                WHERE v.Fecha >= @Desde AND v.Fecha < @Hasta
                  AND v.Estado = @Estado
                  AND (@IdCliente IS NULL OR v.IdCliente = @IdCliente)
                  AND (@IdArticulo IS NULL OR EXISTS (SELECT 1 FROM VentasDetalle d
                                                     WHERE d.IdVenta = v.IdVenta AND d.IdArticulo = @IdArticulo))
                ORDER BY v.Fecha, v.NroVenta";

            var filas = new List<FilaReporteVentas>();
            using (var reader = base.ExecuteReader(query, CommandType.Text,
                new SqlParameter("@Desde", SqlDbType.DateTime) { Value = desde },
                new SqlParameter("@Hasta", SqlDbType.DateTime) { Value = hasta },
                new SqlParameter("@Estado", SqlDbType.Int) { Value = (int)estado },
                ParametroGuid("@IdCliente", idCliente),
                ParametroGuid("@IdArticulo", idArticulo)))
            {
                while (reader.Read())
                {
                    decimal descuento = Convert.ToDecimal(reader["Descuento"]);
                    decimal total = Convert.ToDecimal(reader["Total"]);
                    filas.Add(new FilaReporteVentas
                    {
                        NroVenta = Convert.ToInt32(reader["NroVenta"]),
                        Fecha = Convert.ToDateTime(reader["Fecha"]),
                        Cliente = reader["Cliente"] == DBNull.Value ? string.Empty : reader["Cliente"].ToString(),
                        Estado = (E_EstadoVenta)Convert.ToInt32(reader["Estado"]),
                        Descuento = descuento,
                        Total = total,
                        Subtotal = total + descuento
                    });
                }
            }
            return filas;
        }
        #endregion

        #region "RANKING DE CLIENTES"
        public List<FilaRankingClientes> RankingClientes(DateTime desde, DateTime hasta)
        {
            const string query = @"
                SELECT c.Descripcion AS Cliente, c.TipoDocumento, c.NroDocumento,
                       COUNT(*) AS CantidadCompras, SUM(v.Total) AS Total
                FROM Ventas v
                INNER JOIN Clientes c ON c.IdCliente = v.IdCliente
                WHERE v.Fecha >= @Desde AND v.Fecha < @Hasta
                  AND v.Estado = @Cobrada
                GROUP BY c.IdCliente, c.Descripcion, c.TipoDocumento, c.NroDocumento
                ORDER BY Total DESC, CantidadCompras DESC, c.Descripcion";

            var filas = new List<FilaRankingClientes>();
            using (var reader = base.ExecuteReader(query, CommandType.Text,
                new SqlParameter("@Desde", SqlDbType.DateTime) { Value = desde },
                new SqlParameter("@Hasta", SqlDbType.DateTime) { Value = hasta },
                new SqlParameter("@Cobrada", SqlDbType.Int) { Value = (int)E_EstadoVenta.Cobrada }))
            {
                while (reader.Read())
                {
                    string documento = string.Empty;
                    if (reader["NroDocumento"] != DBNull.Value && !string.IsNullOrWhiteSpace(reader["NroDocumento"].ToString()))
                    {
                        string tipo = reader["TipoDocumento"] == DBNull.Value
                            ? string.Empty
                            : ((E_TipoDocumento)Convert.ToInt32(reader["TipoDocumento"])).ToString() + " ";
                        documento = tipo + reader["NroDocumento"].ToString();
                    }

                    filas.Add(new FilaRankingClientes
                    {
                        Cliente = reader["Cliente"].ToString(),
                        Documento = documento,
                        CantidadCompras = Convert.ToInt32(reader["CantidadCompras"]),
                        Total = Convert.ToDecimal(reader["Total"])
                    });
                }
            }
            return filas;
        }
        #endregion

        #region "COMPRAS POR PROVEEDOR"
        public List<FilaReporteProveedores> Proveedores(DateTime desde, DateTime hasta, Guid? idProveedor)
        {
            // Una compra tiene a lo sumo una recepción activa (RecepcionesBLL lo impide); las
            // anuladas no cuentan. AVG ignora las compras sin recepción (NULL).
            const string query = @"
                SELECT p.Descripcion AS Proveedor, p.Cuit,
                       COUNT(*) AS CantidadCompras,
                       COUNT(r.IdRecepcion) AS CantidadRecibidas,
                       SUM(c.Total) AS CostoTotal,
                       AVG(CAST(DATEDIFF(MINUTE, c.Fecha, r.Fecha) AS DECIMAL(18, 4)) / 1440) AS PromedioEntregaDias
                FROM Compras c
                INNER JOIN Proveedores p ON p.IdProveedor = c.IdProveedor
                LEFT JOIN Recepciones r ON r.IdCompra = c.IdCompra AND r.Estado = @Activo
                WHERE c.Fecha >= @Desde AND c.Fecha < @Hasta
                  AND c.Estado <> @Anulada
                  AND (@IdProveedor IS NULL OR c.IdProveedor = @IdProveedor)
                GROUP BY p.IdProveedor, p.Descripcion, p.Cuit
                ORDER BY CostoTotal DESC, p.Descripcion";

            var filas = new List<FilaReporteProveedores>();
            using (var reader = base.ExecuteReader(query, CommandType.Text,
                new SqlParameter("@Desde", SqlDbType.DateTime) { Value = desde },
                new SqlParameter("@Hasta", SqlDbType.DateTime) { Value = hasta },
                new SqlParameter("@Activo", SqlDbType.Int) { Value = (int)E_Estados.Activo },
                new SqlParameter("@Anulada", SqlDbType.Int) { Value = (int)E_EstadoCompra.Anulada },
                ParametroGuid("@IdProveedor", idProveedor)))
            {
                while (reader.Read())
                {
                    filas.Add(new FilaReporteProveedores
                    {
                        Proveedor = reader["Proveedor"].ToString(),
                        Cuit = reader["Cuit"] == DBNull.Value ? string.Empty : reader["Cuit"].ToString(),
                        CantidadCompras = Convert.ToInt32(reader["CantidadCompras"]),
                        CantidadRecibidas = Convert.ToInt32(reader["CantidadRecibidas"]),
                        CostoTotal = Convert.ToDecimal(reader["CostoTotal"]),
                        PromedioEntregaDias = reader["PromedioEntregaDias"] == DBNull.Value
                            ? (decimal?)null
                            : Convert.ToDecimal(reader["PromedioEntregaDias"])
                    });
                }
            }
            return filas;
        }
        #endregion

        #region "STOCK"
        public List<FilaStockActual> StockActual(Guid? idCatalogo)
        {
            const string query = @"
                SELECT a.Codigo, a.Descripcion, a.StockActual,
                       ISNULL((SELECT STRING_AGG(c.Descripcion, ', ') WITHIN GROUP (ORDER BY c.Descripcion)
                               FROM articulos_catalogos ac
                               INNER JOIN catalogos c ON c.IdCatalogo = ac.IdCatalogo
                               WHERE ac.IdArticulo = a.IdArticulo AND c.Estado = @Activo), '') AS Catalogos
                FROM Articulos a
                WHERE a.Estado = @Activo
                  AND (@IdCatalogo IS NULL OR EXISTS (SELECT 1 FROM articulos_catalogos ac
                                                     WHERE ac.IdArticulo = a.IdArticulo AND ac.IdCatalogo = @IdCatalogo))
                ORDER BY a.Descripcion";

            var filas = new List<FilaStockActual>();
            using (var reader = base.ExecuteReader(query, CommandType.Text,
                new SqlParameter("@Activo", SqlDbType.Int) { Value = (int)E_Estados.Activo },
                ParametroGuid("@IdCatalogo", idCatalogo)))
            {
                while (reader.Read())
                {
                    filas.Add(new FilaStockActual
                    {
                        Codigo = reader["Codigo"].ToString(),
                        Descripcion = reader["Descripcion"].ToString(),
                        Catalogos = reader["Catalogos"].ToString(),
                        StockActual = Convert.ToDecimal(reader["StockActual"])
                    });
                }
            }
            return filas;
        }

        public List<FilaMovimientoStock> MovimientosStock(DateTime desde, DateTime hasta, Guid? idArticulo, E_TipoMovimientoStock? tipo)
        {
            const string query = @"
                SELECT m.Fecha, m.TipoMovimiento, a.Codigo, a.Descripcion AS Articulo, i.Cantidad
                FROM MovimientosStock m
                INNER JOIN MovimientosItem i ON i.IdMovimientoStock = m.IdMovimientoStock
                INNER JOIN Articulos a ON a.IdArticulo = i.IdArticulo
                WHERE m.Fecha >= @Desde AND m.Fecha < @Hasta
                  AND m.Estado = @Activo
                  AND (@IdArticulo IS NULL OR i.IdArticulo = @IdArticulo)
                  AND (@Tipo IS NULL OR m.TipoMovimiento = @Tipo)
                ORDER BY m.Fecha, a.Descripcion";

            var filas = new List<FilaMovimientoStock>();
            using (var reader = base.ExecuteReader(query, CommandType.Text,
                new SqlParameter("@Desde", SqlDbType.DateTime) { Value = desde },
                new SqlParameter("@Hasta", SqlDbType.DateTime) { Value = hasta },
                new SqlParameter("@Activo", SqlDbType.Int) { Value = (int)E_Estados.Activo },
                ParametroGuid("@IdArticulo", idArticulo),
                new SqlParameter("@Tipo", SqlDbType.Int) { Value = tipo.HasValue ? (object)(int)tipo.Value : DBNull.Value }))
            {
                while (reader.Read())
                {
                    filas.Add(new FilaMovimientoStock
                    {
                        Fecha = Convert.ToDateTime(reader["Fecha"]),
                        Tipo = (E_TipoMovimientoStock)Convert.ToInt32(reader["TipoMovimiento"]),
                        Codigo = reader["Codigo"].ToString(),
                        Articulo = reader["Articulo"].ToString(),
                        Cantidad = Convert.ToDecimal(reader["Cantidad"])
                    });
                }
            }
            return filas;
        }
        #endregion

        #region "HELPERS"
        /// <summary>
        /// Parámetro uniqueidentifier opcional: null viaja como DBNull (filtro "Todos").
        /// </summary>
        private static SqlParameter ParametroGuid(string nombre, Guid? valor)
        {
            return new SqlParameter(nombre, SqlDbType.UniqueIdentifier)
            {
                Value = valor.HasValue ? (object)valor.Value : DBNull.Value
            };
        }
        #endregion
    }
}
