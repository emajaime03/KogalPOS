using DAL.Contracts;
using DAL.Contracts.UnitOfWork;
using Domain;
using Services.DAL.Contracts;
using System.Data.SqlClient;

namespace DAL.Implementations.SqlServer.UnitOfWork
{
    public class BusinessUnitOfWorkRepository : IBusinessUnitOfWorkRepository
    {
        public IGenericRepository<Proveedor> ProveedorRepository { get; }
        public IArticulosRepository ArticuloRepository { get; }
        public IGenericRepository<Cliente> ClienteRepository { get; }
        public IGenericRepository<MovimientoStock> MovimientoStockRepository { get; }
        public IListaPreciosRepository ListaPrecioRepository { get; }
        public ICatalogosRepository CatalogoRepository { get; }
        public IGenericRepository<Venta> VentaRepository { get; }
        public IDocumentoRepository DocumentoRepository { get; }
        public ICompraRepository CompraRepository { get; }
        public IRecepcionRepository RecepcionRepository { get; }
        public IReportesRepository ReportesRepository { get; }


        public BusinessUnitOfWorkRepository(SqlConnection context, SqlTransaction transaction)
        {
            ProveedorRepository = new ProveedorRepository(context, transaction);
            ArticuloRepository = new ArticuloRepository(context, transaction);
            ClienteRepository = new ClienteRepository(context, transaction);
            MovimientoStockRepository = new MovimientoStockRepository(context, transaction);
            ListaPrecioRepository = new ListaPrecioRepository(context, transaction);
            CatalogoRepository = new CatalogoRepository(context, transaction);
            VentaRepository = new VentaRepository(context, transaction);
            DocumentoRepository = new DocumentoRepository(context, transaction);
            CompraRepository = new CompraRepository(context, transaction);
            RecepcionRepository = new RecepcionRepository(context, transaction);
            ReportesRepository = new ReportesRepository(context, transaction);
        }
    }
}
