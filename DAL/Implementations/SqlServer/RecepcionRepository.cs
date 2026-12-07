using DAL.Contracts;
using DAL.Implementations.SqlServer.Mappers;
using Domain;
using Services.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAL.Implementations.SqlServer
{
    /// <summary>
    /// Repositorio para Recepciones de mercadería.
    /// Soporta lectura (GetAll, GetById, GetActivaByCompra), inserción (Add, cabecera + detalle +
    /// NroRecepcion correlativo) y anulación lógica. No soporta Update: una recepción no se modifica,
    /// se anula y se registra otra (la anulación revierte el stock desde el BLL).
    /// </summary>
    public sealed class RecepcionRepository : BusinessRepository, IRecepcionRepository
    {
        private const string COLUMNAS = "IdRecepcion, NroRecepcion, IdCompra, Fecha, Estado, Observaciones";
        private const string COLUMNAS_DETALLE = "IdRecepcionDetalle, IdRecepcion, IdArticulo, Cantidad";

        public RecepcionRepository(SqlConnection context, SqlTransaction transaction)
            : base(context, transaction)
        {
        }

        /// <summary>
        /// Obtiene todas las recepciones (solo cabecera, sin ítems), más recientes primero.
        /// </summary>
        public List<Recepcion> GetAll()
        {
            List<Recepcion> recepciones = new List<Recepcion>();

            string query = $"SELECT {COLUMNAS} FROM Recepciones ORDER BY NroRecepcion DESC";
            using (var reader = base.ExecuteReader(query, CommandType.Text))
            {
                while (reader.Read())
                {
                    object[] data = new object[reader.FieldCount];
                    reader.GetValues(data);
                    recepciones.Add(RecepcionMapper.Current.Fill(data));
                }
            }

            return recepciones;
        }

        /// <summary>
        /// Obtiene una recepción por ID incluyendo su detalle.
        /// </summary>
        public Recepcion GetById(Guid id)
        {
            Recepcion recepcion = null;

            string queryCabecera = $"SELECT {COLUMNAS} FROM Recepciones WHERE IdRecepcion = @Id";
            using (var reader = base.ExecuteReader(queryCabecera, CommandType.Text,
                new SqlParameter[] { new SqlParameter("@Id", id) }))
            {
                if (reader.Read())
                {
                    object[] data = new object[reader.FieldCount];
                    reader.GetValues(data);
                    recepcion = RecepcionMapper.Current.Fill(data);
                }
            }

            if (recepcion == null) return null;

            CargarItems(recepcion);

            return recepcion;
        }

        /// <summary>
        /// Recepción activa (no anulada) de una compra, con su detalle. Null si no tiene.
        /// </summary>
        public Recepcion GetActivaByCompra(Guid idCompra)
        {
            Recepcion recepcion = null;

            string query = $"SELECT {COLUMNAS} FROM Recepciones WHERE IdCompra = @IdCompra AND Estado = @Estado";
            using (var reader = base.ExecuteReader(query, CommandType.Text, new SqlParameter[]
            {
                new SqlParameter("@IdCompra", idCompra),
                new SqlParameter("@Estado", (int)E_Estados.Activo)
            }))
            {
                if (reader.Read())
                {
                    object[] data = new object[reader.FieldCount];
                    reader.GetValues(data);
                    recepcion = RecepcionMapper.Current.Fill(data);
                }
            }

            if (recepcion == null) return null;

            CargarItems(recepcion);

            return recepcion;
        }

        /// <summary>
        /// Inserta una recepción completa: cabecera (con NroRecepcion correlativo) + detalle.
        /// Asigna el NroRecepcion generado al objeto recibido.
        /// </summary>
        public void Add(Recepcion recepcion)
        {
            // Correlativo dentro de la transacción
            object max = base.ExecuteScalar("SELECT ISNULL(MAX(NroRecepcion), 0) + 1 FROM Recepciones", CommandType.Text);
            recepcion.NroRecepcion = Convert.ToInt32(max);

            string queryCabecera = $@"INSERT INTO Recepciones ({COLUMNAS})
                                      VALUES (@Id, @NroRecepcion, @IdCompra, @Fecha, @Estado, @Observaciones)";
            base.ExecuteNonQuery(queryCabecera, CommandType.Text, new SqlParameter[]
            {
                new SqlParameter("@Id", recepcion.IdRecepcion),
                new SqlParameter("@NroRecepcion", recepcion.NroRecepcion),
                new SqlParameter("@IdCompra", recepcion.IdCompra),
                new SqlParameter("@Fecha", recepcion.Fecha),
                new SqlParameter("@Estado", (int)recepcion.Estado),
                new SqlParameter("@Observaciones", (object)recepcion.Observaciones ?? DBNull.Value)
            });

            foreach (var item in recepcion.Items)
            {
                string queryItem = $@"INSERT INTO RecepcionesDetalle ({COLUMNAS_DETALLE})
                                      VALUES (@IdItem, @IdRecepcion, @IdArt, @Cantidad)";
                base.ExecuteNonQuery(queryItem, CommandType.Text, new SqlParameter[]
                {
                    new SqlParameter("@IdItem", item.IdRecepcionDetalle),
                    new SqlParameter("@IdRecepcion", recepcion.IdRecepcion),
                    new SqlParameter("@IdArt", item.IdArticulo),
                    new SqlParameter("@Cantidad", item.Cantidad)
                });
            }
        }

        /// <summary>
        /// Anulación lógica: cambia Estado a Inactivo.
        /// </summary>
        public void Remove(Guid id)
        {
            string query = "UPDATE Recepciones SET Estado = @Estado WHERE IdRecepcion = @Id";
            base.ExecuteNonQuery(query, CommandType.Text, new SqlParameter[]
            {
                new SqlParameter("@Id", id),
                new SqlParameter("@Estado", (int)E_Estados.Inactivo)
            });
        }

        /// <summary>
        /// Restauración: cambia Estado a Activo.
        /// </summary>
        public void Restore(Guid id)
        {
            string query = "UPDATE Recepciones SET Estado = @Estado WHERE IdRecepcion = @Id";
            base.ExecuteNonQuery(query, CommandType.Text, new SqlParameter[]
            {
                new SqlParameter("@Id", id),
                new SqlParameter("@Estado", (int)E_Estados.Activo)
            });
        }

        public void Update(Recepcion obj)
        {
            throw new NotImplementedException();
        }

        #region "PRIVADOS"

        private void CargarItems(Recepcion recepcion)
        {
            string queryItems = $"SELECT {COLUMNAS_DETALLE} FROM RecepcionesDetalle WHERE IdRecepcion = @Id";
            using (var reader = base.ExecuteReader(queryItems, CommandType.Text,
                new SqlParameter[] { new SqlParameter("@Id", recepcion.IdRecepcion) }))
            {
                while (reader.Read())
                {
                    object[] data = new object[reader.FieldCount];
                    reader.GetValues(data);
                    recepcion.Items.Add(RecepcionDetalleMapper.Current.Fill(data));
                }
            }
        }

        #endregion
    }
}
