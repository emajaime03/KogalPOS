using DAL.Factories;
using Domain;
using Domain.BLL;
using Domain.DTOs;
using Domain.Enums;
using Services.Domain.Enums;
using Services.Facade;
using Services.Facade.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Services
{
    /// <summary>
    /// Recepción de mercadería. Es el evento que suma stock: al confirmarla se genera, en la misma
    /// transacción, un MovimientoStock de Alta y la compra pasa a Recibida. Anularla genera el
    /// movimiento de Baja inverso y devuelve la compra a Enviada.
    /// Una compra admite una única recepción activa.
    /// </summary>
    public sealed class RecepcionesBLL
    {
        #region Singleton
        private readonly static RecepcionesBLL _instance = new RecepcionesBLL();

        public static RecepcionesBLL Current
        {
            get { return _instance; }
        }

        private RecepcionesBLL() { }
        #endregion

        /// <summary>
        /// Compras en estado Enviada, con su detalle, para elegir cuál recepcionar.
        /// </summary>
        public ResComprasARecibirObtener ObtenerComprasARecibir(ReqComprasARecibirObtener req)
        {
            ResComprasARecibirObtener res = new ResComprasARecibirObtener();

            try
            {
                using (var context = BusinessFactory.UnitOfWork.Create(useTransaction: false))
                {
                    var compras = context.Repositories.CompraRepository.GetEnviadas();
                    var proveedores = context.Repositories.ProveedorRepository.GetAll();
                    var dictProv = proveedores.ToDictionary(p => p.IdProveedor, p => p.Descripcion);

                    var idsArticulos = compras.SelectMany(c => c.Items).Select(i => i.IdArticulo).Distinct().ToList();
                    var articulos = idsArticulos.Count > 0
                        ? context.Repositories.ArticuloRepository.GetByIds(idsArticulos).ToList()
                        : new List<Articulo>();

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
                        Total = c.Total,
                        Items = c.Items.Select(i =>
                        {
                            var art = articulos.FirstOrDefault(a => a.IdArticulo == i.IdArticulo);
                            return new CompraItemDTO
                            {
                                IdArticulo = i.IdArticulo,
                                Codigo = art != null ? art.Codigo : string.Empty,
                                Descripcion = art != null ? art.Descripcion : "Articulo Inexistente",
                                Cantidad = i.Cantidad,
                                PrecioUnitario = i.PrecioUnitario
                            };
                        }).ToList()
                    }).ToList();
                    res.Success = true;
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "No se pudo obtener el listado de compras a recibir.";
                ex.Handle(this);
            }

            return res;
        }

        /// <summary>
        /// Listado de recepciones (cabeceras), con Nº de compra y proveedor resueltos.
        /// </summary>
        public ResRecepcionesObtener ObtenerLista(ReqRecepcionesObtener req)
        {
            ResRecepcionesObtener res = new ResRecepcionesObtener();

            try
            {
                using (var context = BusinessFactory.UnitOfWork.Create(useTransaction: false))
                {
                    var recepciones = context.Repositories.RecepcionRepository.GetAll();
                    var compras = context.Repositories.CompraRepository.GetAll();
                    var proveedores = context.Repositories.ProveedorRepository.GetAll();
                    var dictProv = proveedores.ToDictionary(p => p.IdProveedor, p => p.Descripcion);

                    res.Recepciones = recepciones.Select(r =>
                    {
                        var compra = compras.FirstOrDefault(c => c.IdCompra == r.IdCompra);
                        return new RecepcionDTO
                        {
                            IdRecepcion = r.IdRecepcion,
                            NroRecepcion = r.NroRecepcion,
                            IdCompra = r.IdCompra,
                            NroCompra = compra != null ? compra.NroCompra : 0,
                            Fecha = r.Fecha,
                            Estado = r.Estado,
                            Observaciones = r.Observaciones,
                            DescripcionProveedor = (compra != null && dictProv.ContainsKey(compra.IdProveedor))
                                ? dictProv[compra.IdProveedor]
                                : "Proveedor Inexistente"
                        };
                    }).ToList();
                    res.Success = true;
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "No se pudo obtener el listado de recepciones.";
                ex.Handle(this);
            }

            return res;
        }

        /// <summary>
        /// Detalle de una recepción: lo recibido por artículo, más la cantidad originalmente pedida.
        /// </summary>
        public ResRecepcionObtener Obtener(ReqRecepcionObtener req)
        {
            ResRecepcionObtener res = new ResRecepcionObtener();

            try
            {
                using (var context = BusinessFactory.UnitOfWork.Create(useTransaction: false))
                {
                    var recepcion = context.Repositories.RecepcionRepository.GetById(req.Id);
                    if (recepcion == null)
                    {
                        res.Success = false;
                        res.Message = "Recepción no encontrada.";
                        return res;
                    }

                    var compra = context.Repositories.CompraRepository.GetById(recepcion.IdCompra);

                    var dto = new RecepcionDTO
                    {
                        IdRecepcion = recepcion.IdRecepcion,
                        NroRecepcion = recepcion.NroRecepcion,
                        IdCompra = recepcion.IdCompra,
                        NroCompra = compra != null ? compra.NroCompra : 0,
                        Fecha = recepcion.Fecha,
                        Estado = recepcion.Estado,
                        Observaciones = recepcion.Observaciones
                    };

                    if (compra != null)
                    {
                        var proveedor = context.Repositories.ProveedorRepository.GetById(compra.IdProveedor);
                        dto.DescripcionProveedor = proveedor != null ? proveedor.Descripcion : "Proveedor Inexistente";
                    }

                    var articulos = context.Repositories.ArticuloRepository
                        .GetByIds(recepcion.Items.Select(i => i.IdArticulo).Distinct().ToList())
                        .ToList();

                    foreach (var item in recepcion.Items)
                    {
                        var articulo = articulos.FirstOrDefault(a => a.IdArticulo == item.IdArticulo);
                        var lineaCompra = compra != null
                            ? compra.Items.FirstOrDefault(i => i.IdArticulo == item.IdArticulo)
                            : null;

                        dto.Items.Add(new RecepcionItemDTO
                        {
                            IdArticulo = item.IdArticulo,
                            Codigo = articulo != null ? articulo.Codigo : string.Empty,
                            Descripcion = articulo != null ? articulo.Descripcion : "Articulo Inexistente",
                            CantidadPedida = lineaCompra != null ? lineaCompra.Cantidad : item.Cantidad,
                            Cantidad = item.Cantidad
                        });
                    }

                    res.Recepcion = dto;
                    res.Success = true;
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "No se pudo obtener la recepción.";
                ex.Handle(this);
            }

            return res;
        }

        /// <summary>
        /// Confirma la recepción: persiste Recepcion + detalle, ingresa el stock realmente recibido
        /// (MovimientoStock Alta) y deja la compra en Recibida. Todo en una transacción.
        /// </summary>
        public ResRecepcionConfirmar Confirmar(ReqRecepcionConfirmar req)
        {
            ResRecepcionConfirmar res = new ResRecepcionConfirmar();

            try
            {
                var items = req.Items != null
                    ? req.Items.Where(i => i.Cantidad > 0).ToList()
                    : new List<RecepcionItemDTO>();

                if (items.Count == 0)
                {
                    res.Success = false;
                    res.Message = "Debe recibir al menos un artículo.";
                    return res;
                }

                using (var context = BusinessFactory.UnitOfWork.Create())
                {
                    var compra = context.Repositories.CompraRepository.GetById(req.IdCompra);
                    if (compra == null)
                    {
                        res.Success = false;
                        res.Message = "Compra no encontrada.";
                        return res;
                    }
                    if (compra.Estado != E_EstadoCompra.Enviada)
                    {
                        res.Success = false;
                        res.Message = "Sólo se puede recibir una compra enviada.";
                        return res;
                    }
                    if (context.Repositories.RecepcionRepository.GetActivaByCompra(req.IdCompra) != null)
                    {
                        res.Success = false;
                        res.Message = "La compra seleccionada ya tiene una recepción registrada.";
                        return res;
                    }

                    // No se puede recibir más de lo pedido en ninguna línea.
                    foreach (var item in items)
                    {
                        var linea = compra.Items.FirstOrDefault(i => i.IdArticulo == item.IdArticulo);
                        if (linea == null || item.Cantidad > linea.Cantidad)
                        {
                            res.Success = false;
                            res.Message = "No se puede recibir más de lo pedido.";
                            return res;
                        }
                    }

                    // 1. Recepción + detalle (genera NroRecepcion)
                    var idRecepcion = Guid.NewGuid();
                    var recepcion = new Recepcion
                    {
                        IdRecepcion = idRecepcion,
                        IdCompra = req.IdCompra,
                        Fecha = DateTime.Now,
                        Estado = E_Estados.Activo,
                        Observaciones = req.Observaciones
                    };
                    foreach (var item in items)
                    {
                        recepcion.Items.Add(new RecepcionDetalle
                        {
                            IdRecepcionDetalle = Guid.NewGuid(),
                            IdRecepcion = idRecepcion,
                            IdArticulo = item.IdArticulo,
                            Cantidad = item.Cantidad
                        });
                    }
                    context.Repositories.RecepcionRepository.Add(recepcion);

                    // 2. Ingreso de stock (MovimientoStock Alta)
                    context.Repositories.MovimientoStockRepository.Add(
                        CrearMovimiento(recepcion.Items, E_TipoMovimientoStock.Alta));

                    // 3. La compra queda cumplida
                    context.Repositories.CompraRepository.ActualizarEstado(req.IdCompra, E_EstadoCompra.Recibida);

                    context.SaveChanges();

                    res.NroRecepcion = recepcion.NroRecepcion;
                    res.Success = true;
                    res.Message = "Recepción confirmada. Se actualizó el stock.";

                    BitacoraService.Registrar(req.Sesion, E_ModulosBitacora.Recepciones, E_AccionesBitacora.Alta,
                        $"Recepción N° {recepcion.NroRecepcion} de la orden de compra N° {compra.NroCompra}, {recepcion.Items.Count} artículo(s)");
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "No se pudo confirmar la recepción.";
                ex.Handle(this);
            }

            return res;
        }

        /// <summary>
        /// Anula la recepción: baja lógica, revierte el stock ingresado (MovimientoStock Baja)
        /// y devuelve la compra a Enviada para poder recepcionarla de nuevo. Todo en una transacción.
        /// </summary>
        public ResRecepcionAnular Anular(ReqRecepcionAnular req)
        {
            ResRecepcionAnular res = new ResRecepcionAnular();

            try
            {
                using (var context = BusinessFactory.UnitOfWork.Create())
                {
                    var recepcion = context.Repositories.RecepcionRepository.GetById(req.Id);
                    if (recepcion == null)
                    {
                        res.Success = false;
                        res.Message = "Recepción no encontrada.";
                        return res;
                    }
                    if (recepcion.Estado != E_Estados.Activo)
                    {
                        res.Success = false;
                        res.Message = "La recepción ya está anulada.";
                        return res;
                    }

                    // 1. Anular la recepción
                    context.Repositories.RecepcionRepository.Remove(req.Id);

                    // 2. Revertir el stock ingresado (MovimientoStock Baja)
                    context.Repositories.MovimientoStockRepository.Add(
                        CrearMovimiento(recepcion.Items, E_TipoMovimientoStock.Baja));

                    // 3. La compra vuelve a quedar pendiente de recepción
                    context.Repositories.CompraRepository.ActualizarEstado(recepcion.IdCompra, E_EstadoCompra.Enviada);

                    context.SaveChanges();

                    res.Success = true;
                    res.Message = "Recepción anulada. Se revirtió el stock.";

                    BitacoraService.Registrar(req.Sesion, E_ModulosBitacora.Recepciones, E_AccionesBitacora.Anulacion,
                        $"Recepción N° {recepcion.NroRecepcion}");
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "No se pudo anular la recepción.";
                ex.Handle(this);
            }

            return res;
        }

        #region "PRIVADOS"

        /// <summary>
        /// Arma el MovimientoStock que refleja las líneas de la recepción en el tipo indicado.
        /// </summary>
        private MovimientoStock CrearMovimiento(List<RecepcionDetalle> items, E_TipoMovimientoStock tipo)
        {
            var movimiento = new MovimientoStock
            {
                IdMovimientoStock = Guid.NewGuid(),
                Fecha = DateTime.Now,
                TipoMovimiento = tipo,
                Estado = E_Estados.Activo
            };

            foreach (var item in items)
            {
                movimiento.Items.Add(new MovimientoItem
                {
                    IdMovimientoItem = Guid.NewGuid(),
                    IdMovimientoStock = movimiento.IdMovimientoStock,
                    IdArticulo = item.IdArticulo,
                    Cantidad = item.Cantidad
                });
            }

            return movimiento;
        }

        #endregion
    }
}
