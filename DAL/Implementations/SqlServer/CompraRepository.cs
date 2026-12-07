using DAL.Contracts;
using DAL.Implementations.SqlServer.Mappers;
using Domain;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAL.Implementations.SqlServer
{
    /// <summary>
    /// Repositorio para Compras (órdenes de compra).
    /// Soporta lectura (GetAll, GetById, GetEnviadas), inserción (Add, cabecera + detalle + NroCompra
    /// correlativo), modificación (Update, sólo tiene sentido en estado Pendiente) y anulación lógica.
    /// </summary>
    public sealed class CompraRepository : BusinessRepository, ICompraRepository
    {
        private const string COLUMNAS = "IdCompra, NroCompra, Fecha, Estado, IdProveedor, Observaciones, Total";
        private const string COLUMNAS_DETALLE = "IdCompraDetalle, IdCompra, IdArticulo, Cantidad, PrecioUnitario, Subtotal";

        public CompraRepository(SqlConnection context, SqlTransaction transaction)
            : base(context, transaction)
        {
        }

        /// <summary>
        /// Obtiene todas las compras (solo cabecera, sin ítems), más recientes primero.
        /// </summary>
        public List<Compra> GetAll()
        {
            List<Compra> compras = new List<Compra>();

            string query = $"SELECT {COLUMNAS} FROM Compras ORDER BY NroCompra DESC";
            using (var reader = base.ExecuteReader(query, CommandType.Text))
            {
                while (reader.Read())
                {
                    object[] data = new object[reader.FieldCount];
                    reader.GetValues(data);
                    compras.Add(CompraMapper.Current.Fill(data));
                }
            }

            return compras;
        }

        /// <summary>
        /// Obtiene las compras enviadas al proveedor y todavía no recibidas, con su detalle.
        /// </summary>
        public List<Compra> GetEnviadas()
        {
            List<Compra> compras = new List<Compra>();

            string query = $"SELECT {COLUMNAS} FROM Compras WHERE Estado = @Estado ORDER BY NroCompra DESC";
            using (var reader = base.ExecuteReader(query, CommandType.Text,
                new SqlParameter[] { new SqlParameter("@Estado", (int)E_EstadoCompra.Enviada) }))
            {
                while (reader.Read())
                {
                    object[] data = new object[reader.FieldCount];
                    reader.GetValues(data);
                    compras.Add(CompraMapper.Current.Fill(data));
                }
            }

            foreach (var compra in compras)
            {
                CargarItems(compra);
            }

            return compras;
        }

        /// <summary>
        /// Obtiene una compra por ID incluyendo su detalle.
        /// </summary>
        public Compra GetById(Guid id)
        {
            Compra compra = null;

            string queryCabecera = $"SELECT {COLUMNAS} FROM Compras WHERE IdCompra = @Id";
            using (var reader = base.ExecuteReader(queryCabecera, CommandType.Text,
                new SqlParameter[] { new SqlParameter("@Id", id) }))
            {
                if (reader.Read())
                {
                    object[] data = new object[reader.FieldCount];
                    reader.GetValues(data);
                    compra = CompraMapper.Current.Fill(data);
                }
            }

            if (compra == null) return null;

            CargarItems(compra);

            return compra;
        }

        /// <summary>
        /// Inserta una compra completa: cabecera (con NroCompra correlativo) + detalle.
        /// Asigna el NroCompra generado al objeto recibido.
        /// </summary>
        public void Add(Compra compra)
        {
            // Correlativo dentro de la transacción
            object max = base.ExecuteScalar("SELECT ISNULL(MAX(NroCompra), 0) + 1 FROM Compras", CommandType.Text);
            compra.NroCompra = Convert.ToInt32(max);

            string queryCabecera = $@"INSERT INTO Compras ({COLUMNAS})
                                      VALUES (@Id, @NroCompra, @Fecha, @Estado, @IdProveedor, @Observaciones, @Total)";
            base.ExecuteNonQuery(queryCabecera, CommandType.Text, new SqlParameter[]
            {
                new SqlParameter("@Id", compra.IdCompra),
                new SqlParameter("@NroCompra", compra.NroCompra),
                new SqlParameter("@Fecha", compra.Fecha),
                new SqlParameter("@Estado", (int)compra.Estado),
                new SqlParameter("@IdProveedor", compra.IdProveedor),
                new SqlParameter("@Observaciones", (object)compra.Observaciones ?? DBNull.Value),
                new SqlParameter("@Total", compra.Total)
            });

            InsertarItems(compra);
        }

        /// <summary>
        /// Actualiza la cabecera y reemplaza el detalle completo (borrar + reinsertar).
        /// El BLL sólo lo invoca sobre compras en estado Pendiente.
        /// </summary>
        public void Update(Compra compra)
        {
            string queryCabecera = @"UPDATE Compras
                                     SET IdProveedor = @IdProveedor, Observaciones = @Observaciones, Total = @Total
                                     WHERE IdCompra = @Id";
            base.ExecuteNonQuery(queryCabecera, CommandType.Text, new SqlParameter[]
            {
                new SqlParameter("@Id", compra.IdCompra),
                new SqlParameter("@IdProveedor", compra.IdProveedor),
                new SqlParameter("@Observaciones", (object)compra.Observaciones ?? DBNull.Value),
                new SqlParameter("@Total", compra.Total)
            });

            string queryDeleteItems = "DELETE FROM ComprasDetalle WHERE IdCompra = @Id";
            base.ExecuteNonQuery(queryDeleteItems, CommandType.Text, new SqlParameter[]
            {
                new SqlParameter("@Id", compra.IdCompra)
            });

            InsertarItems(compra);
        }

        /// <summary>
        /// Anulación lógica: cambia Estado a Anulada.
        /// </summary>
        public void Remove(Guid id)
        {
            ActualizarEstado(id, E_EstadoCompra.Anulada);
        }

        /// <summary>
        /// Restauración lógica: vuelve la compra a Pendiente.
        /// </summary>
        public void Restore(Guid id)
        {
            ActualizarEstado(id, E_EstadoCompra.Pendiente);
        }

        /// <summary>
        /// Cambia únicamente el estado de la compra.
        /// </summary>
        public void ActualizarEstado(Guid idCompra, E_EstadoCompra estado)
        {
            string query = "UPDATE Compras SET Estado = @Estado WHERE IdCompra = @Id";
            base.ExecuteNonQuery(query, CommandType.Text, new SqlParameter[]
            {
                new SqlParameter("@Id", idCompra),
                new SqlParameter("@Estado", (int)estado)
            });
        }

        #region "PRIVADOS"

        private void CargarItems(Compra compra)
        {
            string queryItems = $"SELECT {COLUMNAS_DETALLE} FROM ComprasDetalle WHERE IdCompra = @Id";
            using (var reader = base.ExecuteReader(queryItems, CommandType.Text,
                new SqlParameter[] { new SqlParameter("@Id", compra.IdCompra) }))
            {
                while (reader.Read())
                {
                    object[] data = new object[reader.FieldCount];
                    reader.GetValues(data);
                    compra.Items.Add(CompraDetalleMapper.Current.Fill(data));
                }
            }
        }

        private void InsertarItems(Compra compra)
        {
            foreach (var item in compra.Items)
            {
                string queryItem = $@"INSERT INTO ComprasDetalle ({COLUMNAS_DETALLE})
                                      VALUES (@IdItem, @IdCompra, @IdArt, @Cantidad, @PrecioUnitario, @Subtotal)";
                base.ExecuteNonQuery(queryItem, CommandType.Text, new SqlParameter[]
                {
                    new SqlParameter("@IdItem", item.IdCompraDetalle),
                    new SqlParameter("@IdCompra", compra.IdCompra),
                    new SqlParameter("@IdArt", item.IdArticulo),
                    new SqlParameter("@Cantidad", item.Cantidad),
                    new SqlParameter("@PrecioUnitario", item.PrecioUnitario),
                    new SqlParameter("@Subtotal", item.Subtotal)
                });
            }
        }

        #endregion
    }
}
