using DAL.Implementations.SqlServer.Mappers;
using Domain;
using Domain.Enums;
using Services.DAL.Contracts;
using Services.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAL.Implementations.SqlServer
{
    /// <summary>
    /// Repositorio para MovimientosStock.
    /// Soporta lectura (GetAll, GetById), inserción (Add), y eliminación/restauración lógica (Remove/Restore).
    /// No soporta Update (los movimientos no se modifican una vez creados).
    /// </summary>
    public sealed class MovimientoStockRepository : BusinessRepository, IGenericRepository<MovimientoStock>
    {
        public MovimientoStockRepository(SqlConnection context, SqlTransaction transaction)
            : base(context, transaction)
        {
        }

        /// <summary>
        /// Obtiene todos los movimientos de stock (solo cabecera, sin ítems).
        /// </summary>
        public List<MovimientoStock> GetAll()
        {
            List<MovimientoStock> movimientos = new List<MovimientoStock>();

            string query = "SELECT IdMovimientoStock, Fecha, TipoMovimiento, Estado FROM MovimientosStock ORDER BY Fecha DESC";
            using (var reader = base.ExecuteReader(query, CommandType.Text))
            {
                while (reader.Read())
                {
                    object[] data = new object[reader.FieldCount];
                    reader.GetValues(data);
                    movimientos.Add(MovimientoStockMapper.Current.Fill(data));
                }
            }

            return movimientos;
        }

        /// <summary>
        /// Obtiene un movimiento de stock por ID, incluyendo sus ítems con datos del artículo.
        /// </summary>
        public MovimientoStock GetById(Guid id)
        {
            MovimientoStock movimiento = null;

            // Obtener cabecera
            string queryCabecera = "SELECT IdMovimientoStock, Fecha, TipoMovimiento, Estado FROM MovimientosStock WHERE IdMovimientoStock = @Id";
            using (var reader = base.ExecuteReader(queryCabecera, CommandType.Text,
                new SqlParameter[] { new SqlParameter("@Id", id) }))
            {
                if (reader.Read())
                {
                    object[] data = new object[reader.FieldCount];
                    reader.GetValues(data);
                    movimiento = MovimientoStockMapper.Current.Fill(data);
                }
            }

            if (movimiento == null) return null;

            // Obtener ítems puros
            string queryItems = @"SELECT mi.IdMovimientoItem, mi.IdMovimientoStock, mi.IdArticulo, mi.Cantidad
                                  FROM MovimientosItem mi
                                  WHERE mi.IdMovimientoStock = @Id";
            using (var reader = base.ExecuteReader(queryItems, CommandType.Text,
                new SqlParameter[] { new SqlParameter("@Id", id) }))
            {
                while (reader.Read())
                {
                    object[] data = new object[reader.FieldCount];
                    reader.GetValues(data);
                    movimiento.Items.Add(MovimientoItemMapper.Current.Fill(data));
                }
            }

            return movimiento;
        }

        /// <summary>
        /// Inserta un movimiento de stock completo: cabecera + ítems + actualiza StockActual de cada artículo.
        /// Todo dentro de la misma transacción del UnitOfWork.
        /// </summary>
        public void Add(MovimientoStock movimiento)
        {
            // 1. Insertar cabecera
            string queryCabecera = @"INSERT INTO MovimientosStock (IdMovimientoStock, Fecha, TipoMovimiento, Estado) 
                                     VALUES (@Id, @Fecha, @Tipo, @Estado)";
            base.ExecuteNonQuery(queryCabecera, CommandType.Text, new SqlParameter[]
            {
                new SqlParameter("@Id", movimiento.IdMovimientoStock),
                new SqlParameter("@Fecha", movimiento.Fecha),
                new SqlParameter("@Tipo", (int)movimiento.TipoMovimiento),
                new SqlParameter("@Estado", (int)movimiento.Estado)
            });

            // 2. Insertar cada ítem y actualizar StockActual del artículo
            foreach (var item in movimiento.Items)
            {
                // Insertar ítem
                string queryItem = @"INSERT INTO MovimientosItem (IdMovimientoItem, IdMovimientoStock, IdArticulo, Cantidad) 
                                     VALUES (@IdItem, @IdMov, @IdArt, @Cantidad)";
                base.ExecuteNonQuery(queryItem, CommandType.Text, new SqlParameter[]
                {
                    new SqlParameter("@IdItem", item.IdMovimientoItem),
                    new SqlParameter("@IdMov", movimiento.IdMovimientoStock),
                    new SqlParameter("@IdArt", item.IdArticulo),
                    new SqlParameter("@Cantidad", item.Cantidad)
                });

                // Actualizar StockActual del artículo
                string signo = movimiento.TipoMovimiento == E_TipoMovimientoStock.Alta ? "+" : "-";
                string queryStock = $"UPDATE Articulos SET StockActual = StockActual {signo} @Cantidad WHERE IdArticulo = @IdArt";
                base.ExecuteNonQuery(queryStock, CommandType.Text, new SqlParameter[]
                {
                    new SqlParameter("@Cantidad", item.Cantidad),
                    new SqlParameter("@IdArt", item.IdArticulo)
                });
            }
        }

        /// <summary>
        /// Eliminación lógica: cambia Estado a Inactivo y revierte el efecto del movimiento sobre
        /// StockActual. Si el movimiento ya estaba inactivo no hace nada (no revierte dos veces).
        /// </summary>
        public void Remove(Guid id)
        {
            CambiarEstado(id, E_Estados.Activo, E_Estados.Inactivo, "-");
        }

        /// <summary>
        /// Restauración: cambia Estado a Activo y vuelve a aplicar el movimiento sobre StockActual.
        /// Si el movimiento ya estaba activo no hace nada.
        /// </summary>
        public void Restore(Guid id)
        {
            CambiarEstado(id, E_Estados.Inactivo, E_Estados.Activo, "+");
        }

        /// <summary>
        /// Aplica (+) o revierte (-) el movimiento sobre el stock de sus artículos y cambia su estado,
        /// sólo si el movimiento está en el estado de origen. Las cantidades se agrupan por artículo
        /// por si el mismo artículo aparece en más de un ítem.
        /// </summary>
        private void CambiarEstado(Guid id, E_Estados estadoOrigen, E_Estados estadoDestino, string signo)
        {
            string queryStock = $@"UPDATE a SET a.StockActual = a.StockActual {signo} x.Neto
                                   FROM Articulos a
                                   INNER JOIN (SELECT i.IdArticulo,
                                                      SUM(CASE WHEN m.TipoMovimiento = @Alta THEN i.Cantidad ELSE -i.Cantidad END) AS Neto
                                               FROM MovimientosItem i
                                               INNER JOIN MovimientosStock m ON m.IdMovimientoStock = i.IdMovimientoStock
                                               WHERE m.IdMovimientoStock = @Id AND m.Estado = @EstadoOrigen
                                               GROUP BY i.IdArticulo) x ON x.IdArticulo = a.IdArticulo";
            base.ExecuteNonQuery(queryStock, CommandType.Text, new SqlParameter[]
            {
                new SqlParameter("@Id", id),
                new SqlParameter("@Alta", (int)E_TipoMovimientoStock.Alta),
                new SqlParameter("@EstadoOrigen", (int)estadoOrigen)
            });

            string query = "UPDATE MovimientosStock SET Estado = @EstadoDestino WHERE IdMovimientoStock = @Id AND Estado = @EstadoOrigen";
            base.ExecuteNonQuery(query, CommandType.Text, new SqlParameter[]
            {
                new SqlParameter("@Id", id),
                new SqlParameter("@EstadoOrigen", (int)estadoOrigen),
                new SqlParameter("@EstadoDestino", (int)estadoDestino)
            });
        }

        public void Update(MovimientoStock obj)
        {
            throw new NotImplementedException();
        }
    }
}

