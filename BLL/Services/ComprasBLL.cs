using DAL.Contracts.UnitOfWork;
using DAL.Factories;
using Domain;
using Domain.BLL;
using Domain.DTOs;
using Domain.Enums;
using Services.DAL.Contracts.UnitOfWork;
using Services.Domain.Enums;
using Services.Facade;
using Services.Facade.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Services
{
    /// <summary>
    /// Circuito de órdenes de compra: Pendiente -> Enviada -> Recibida, con Anulada como salida
    /// desde Pendiente o Enviada. El paso a Recibida lo hace RecepcionesBLL al confirmar la recepción.
    /// </summary>
    public sealed class ComprasBLL
    {
        #region Singleton
        private readonly static ComprasBLL _instance = new ComprasBLL();

        public static ComprasBLL Current
        {
            get { return _instance; }
        }

        private ComprasBLL() { }
        #endregion

        /// <summary>
        /// Listado de compras (cabeceras), con la descripción del proveedor resuelta.
        /// </summary>
        public ResComprasObtener ObtenerLista(ReqComprasObtener req)
        {
            ResComprasObtener res = new ResComprasObtener();

            try
            {
                using (var context = BusinessFactory.UnitOfWork.Create(useTransaction: false))
                {
                    var compras = context.Repositories.CompraRepository.GetAll();
                    var proveedores = context.Repositories.ProveedorRepository.GetAll();
                    var dictProv = proveedores.ToDictionary(p => p.IdProveedor, p => p.Descripcion);

                    res.Compras = compras.Select(c => new CompraDTO
                    {
                        IdCompra = c.IdCompra,
                        NroCompra = c.NroCompra,
                        Fecha = c.Fecha,
                        Estado = c.Estado,
                        IdProveedor = c.IdProveedor,
                        DescripcionProveedor = dictProv.ContainsKey(c.IdProveedor)
                            ? dictProv[c.IdProveedor]
                            : "Proveedor Inexistente",
                        Observaciones = c.Observaciones,
                        Total = c.Total
                    }).ToList();
                    res.Success = true;
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "No se pudo obtener el listado de compras.";
                ex.Handle(this);
            }

            return res;
        }

        /// <summary>
        /// Detalle de una compra: ítems con código y descripción de artículo + proveedor.
        /// </summary>
        public ResCompraObtener Obtener(ReqCompraObtener req)
        {
            ResCompraObtener res = new ResCompraObtener();

            try
            {
                using (var context = BusinessFactory.UnitOfWork.Create(useTransaction: false))
                {
                    var compra = context.Repositories.CompraRepository.GetById(req.Id);
                    if (compra == null)
                    {
                        res.Success = false;
                        res.Message = "Compra no encontrada.";
                        return res;
                    }

                    res.Compra = ArmarDTO(context, compra);
                    res.Success = true;
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "No se pudo obtener la compra.";
                ex.Handle(this);
            }

            return res;
        }

        /// <summary>
        /// Crea una orden de compra en estado Pendiente, con su detalle y total calculado.
        /// </summary>
        public ResCompraInsertar Insertar(ReqCompraInsertar req)
        {
            ResCompraInsertar res = new ResCompraInsertar();

            try
            {
                if (req.Compra == null || req.Compra.Items == null || req.Compra.Items.Count == 0)
                {
                    res.Success = false;
                    res.Message = "Debe agregar al menos un artículo a la compra.";
                    return res;
                }

                var idCompra = Guid.NewGuid();
                var compra = new Compra
                {
                    IdCompra = idCompra,
                    Fecha = DateTime.Now,
                    Estado = E_EstadoCompra.Pendiente,
                    IdProveedor = req.Compra.IdProveedor,
                    Observaciones = req.Compra.Observaciones
                };

                CargarDetalle(compra, req.Compra.Items);

                using (var context = BusinessFactory.UnitOfWork.Create())
                {
                    context.Repositories.CompraRepository.Add(compra);
                    context.SaveChanges();

                    req.Compra.IdCompra = compra.IdCompra;
                    req.Compra.NroCompra = compra.NroCompra;
                    req.Compra.Fecha = compra.Fecha;
                    req.Compra.Estado = compra.Estado;
                    req.Compra.Total = compra.Total;

                    res.Compra = req.Compra;
                    res.Success = true;
                    res.Message = "Compra creada exitosamente.";

                    BitacoraService.Registrar(req.Sesion, E_ModulosBitacora.Compras, E_AccionesBitacora.Alta,
                        $"Orden de compra N° {compra.NroCompra}, total ${compra.Total:N2}");
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "No se pudo crear la compra.";
                ex.Handle(this);
            }

            return res;
        }

        /// <summary>
        /// Modifica una orden de compra. Sólo se permite mientras esté Pendiente.
        /// </summary>
        public ResCompraModificar Modificar(ReqCompraModificar req)
        {
            ResCompraModificar res = new ResCompraModificar();

            try
            {
                if (req.Compra == null || req.Compra.Items == null || req.Compra.Items.Count == 0)
                {
                    res.Success = false;
                    res.Message = "Debe agregar al menos un artículo a la compra.";
                    return res;
                }

                using (var context = BusinessFactory.UnitOfWork.Create())
                {
                    var existente = context.Repositories.CompraRepository.GetById(req.Compra.IdCompra);
                    if (existente == null)
                    {
                        res.Success = false;
                        res.Message = "Compra no encontrada.";
                        return res;
                    }
                    if (existente.Estado != E_EstadoCompra.Pendiente)
                    {
                        res.Success = false;
                        res.Message = "Sólo se puede modificar una compra pendiente.";
                        return res;
                    }

                    var compra = new Compra
                    {
                        IdCompra = existente.IdCompra,
                        NroCompra = existente.NroCompra,
                        Fecha = existente.Fecha,
                        Estado = existente.Estado,
                        IdProveedor = req.Compra.IdProveedor,
                        Observaciones = req.Compra.Observaciones
                    };

                    CargarDetalle(compra, req.Compra.Items);

                    context.Repositories.CompraRepository.Update(compra);
                    context.SaveChanges();

                    res.Success = true;
                    res.Message = "Compra modificada exitosamente.";

                    BitacoraService.Registrar(req.Sesion, E_ModulosBitacora.Compras, E_AccionesBitacora.Modificacion,
                        $"Orden de compra N° {compra.NroCompra}, total ${compra.Total:N2}");
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "No se pudo modificar la compra.";
                ex.Handle(this);
            }

            return res;
        }

        /// <summary>
        /// Envía la compra al proveedor: Pendiente -> Enviada. Recién ahí puede recepcionarse.
        /// </summary>
        public ResCompraEnviar Enviar(ReqCompraEnviar req)
        {
            ResCompraEnviar res = new ResCompraEnviar();

            try
            {
                using (var context = BusinessFactory.UnitOfWork.Create())
                {
                    var compra = context.Repositories.CompraRepository.GetById(req.Id);
                    if (compra == null)
                    {
                        res.Success = false;
                        res.Message = "Compra no encontrada.";
                        return res;
                    }
                    if (compra.Estado != E_EstadoCompra.Pendiente)
                    {
                        res.Success = false;
                        res.Message = "Sólo se puede enviar una compra pendiente.";
                        return res;
                    }

                    context.Repositories.CompraRepository.ActualizarEstado(req.Id, E_EstadoCompra.Enviada);
                    context.SaveChanges();

                    res.Success = true;
                    res.Message = "Compra enviada exitosamente.";

                    BitacoraService.Registrar(req.Sesion, E_ModulosBitacora.Compras, E_AccionesBitacora.Envio,
                        $"Orden de compra N° {compra.NroCompra}");
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "No se pudo enviar la compra.";
                ex.Handle(this);
            }

            return res;
        }

        /// <summary>
        /// Anula la compra. Sólo se permite en Pendiente o Enviada: una compra ya recibida
        /// movió stock, y para deshacerla primero hay que anular su recepción.
        /// </summary>
        public ResCompraAnular Anular(ReqCompraAnular req)
        {
            ResCompraAnular res = new ResCompraAnular();

            try
            {
                using (var context = BusinessFactory.UnitOfWork.Create())
                {
                    var compra = context.Repositories.CompraRepository.GetById(req.Id);
                    if (compra == null)
                    {
                        res.Success = false;
                        res.Message = "Compra no encontrada.";
                        return res;
                    }
                    if (compra.Estado == E_EstadoCompra.Anulada)
                    {
                        res.Success = false;
                        res.Message = "La compra ya está anulada.";
                        return res;
                    }
                    if (compra.Estado == E_EstadoCompra.Recibida)
                    {
                        res.Success = false;
                        res.Message = "La compra ya fue recibida y no puede anularse.";
                        return res;
                    }

                    context.Repositories.CompraRepository.Remove(req.Id);
                    context.SaveChanges();

                    res.Success = true;
                    res.Message = "Compra anulada exitosamente.";

                    BitacoraService.Registrar(req.Sesion, E_ModulosBitacora.Compras, E_AccionesBitacora.Anulacion,
                        $"Orden de compra N° {compra.NroCompra}");
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "No se pudo anular la compra.";
                ex.Handle(this);
            }

            return res;
        }

        #region "PRIVADOS"

        /// <summary>
        /// Vuelca los ítems del DTO al dominio calculando Subtotal por línea y el Total de la compra.
        /// </summary>
        private void CargarDetalle(Compra compra, List<CompraItemDTO> items)
        {
            decimal total = 0;

            foreach (var item in items)
            {
                decimal subtotal = item.Cantidad * item.PrecioUnitario;
                compra.Items.Add(new CompraDetalle
                {
                    IdCompraDetalle = Guid.NewGuid(),
                    IdCompra = compra.IdCompra,
                    IdArticulo = item.IdArticulo,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = item.PrecioUnitario,
                    Subtotal = subtotal
                });
                total += subtotal;
            }

            compra.Total = total;
        }

        /// <summary>
        /// Arma el DTO completo de una compra resolviendo proveedor y datos de artículo.
        /// </summary>
        private CompraDTO ArmarDTO(IUnitOfWorkAdapter<IBusinessUnitOfWorkRepository> context, Compra compra)
        {
            var dto = new CompraDTO
            {
                IdCompra = compra.IdCompra,
                NroCompra = compra.NroCompra,
                Fecha = compra.Fecha,
                Estado = compra.Estado,
                IdProveedor = compra.IdProveedor,
                Observaciones = compra.Observaciones,
                Total = compra.Total
            };

            var proveedor = context.Repositories.ProveedorRepository.GetById(compra.IdProveedor);
            dto.DescripcionProveedor = proveedor != null ? proveedor.Descripcion : "Proveedor Inexistente";

            var articulos = context.Repositories.ArticuloRepository
                .GetByIds(compra.Items.Select(i => i.IdArticulo).Distinct().ToList())
                .ToList();

            foreach (var item in compra.Items)
            {
                var articulo = articulos.FirstOrDefault(a => a.IdArticulo == item.IdArticulo);
                dto.Items.Add(new CompraItemDTO
                {
                    IdArticulo = item.IdArticulo,
                    Codigo = articulo != null ? articulo.Codigo : string.Empty,
                    Descripcion = articulo != null ? articulo.Descripcion : "Articulo Inexistente",
                    Cantidad = item.Cantidad,
                    PrecioUnitario = item.PrecioUnitario
                });
            }

            return dto;
        }

        #endregion
    }
}
