using DAL.Contracts;
using DAL.Factories;
using Domain;
using Domain.BLL;
using Services.Domain.Enums;
using Services.Facade;
using Services.Facade.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Services
{
    public sealed class ClientesBLL
    {
        #region Singleton
        private readonly static ClientesBLL _instance = new ClientesBLL();

        public static ClientesBLL Current
        {
            get { return _instance; }
        }

        private ClientesBLL()
        {
        }
        #endregion

        public ResClientesObtener ObtenerLista(ReqClientesObtener req)
        {
            ResClientesObtener res = new ResClientesObtener();

            using (var context = BusinessFactory.UnitOfWork.Create(useTransaction: false))
            {
                res.Clientes = context.Repositories.ClienteRepository.GetAll();
                res.Success = true;
            }

            return res;
        }

        public ResClienteObtener Obtener(ReqClienteObtener req)
        {
            ResClienteObtener res = new ResClienteObtener();

            using (var context = BusinessFactory.UnitOfWork.Create(useTransaction: false))
            {
                res.Cliente = context.Repositories.ClienteRepository.GetById(req.Id);
                res.Success = res.Cliente != null;

                if (!res.Success)
                    res.Message = "Cliente no encontrado.";
            }

            return res;
        }

        public ResClienteInsertar Insertar(ReqClienteInsertar req)
        {
            ResClienteInsertar res = new ResClienteInsertar();

            try
            {
                req.Cliente.IdCliente = Guid.NewGuid();
                req.Cliente.Estado = E_Estados.Activo;

                using (var context = BusinessFactory.UnitOfWork.Create())
                {
                    string error = ValidarUnicidad(req.Cliente, context.Repositories.ClienteRepository.GetAll())
                        ?? ValidarListaPrecio(req.Cliente, context.Repositories.ListaPrecioRepository);
                    if (error != null)
                    {
                        res.Success = false;
                        res.Message = error;
                        return res;
                    }

                    context.Repositories.ClienteRepository.Add(req.Cliente);
                    context.SaveChanges();
                    res.Cliente = req.Cliente;
                    res.Success = true;
                    res.Message = "Cliente creado exitosamente.";

                    BitacoraService.Registrar(req.Sesion, E_ModulosBitacora.Clientes, E_AccionesBitacora.Alta,
                        $"Cliente '{req.Cliente.Descripcion}' ({req.Cliente.TipoDocumento} {req.Cliente.NroDocumento})");
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "No se pudo crear el cliente.";
                ex.Handle(this);
            }

            return res;
        }

        public ResClienteModificar Modificar(ReqClienteModificar req)
        {
            ResClienteModificar res = new ResClienteModificar();

            try
            {
                using (var context = BusinessFactory.UnitOfWork.Create())
                {
                    string error = ValidarUnicidad(req.Cliente, context.Repositories.ClienteRepository.GetAll())
                        ?? ValidarListaPrecio(req.Cliente, context.Repositories.ListaPrecioRepository);
                    if (error != null)
                    {
                        res.Success = false;
                        res.Message = error;
                        return res;
                    }

                    context.Repositories.ClienteRepository.Update(req.Cliente);
                    context.SaveChanges();
                    res.Cliente = req.Cliente;
                    res.Success = true;
                    res.Message = "Cliente modificado exitosamente.";

                    BitacoraService.Registrar(req.Sesion, E_ModulosBitacora.Clientes, E_AccionesBitacora.Modificacion,
                        $"Cliente '{req.Cliente.Descripcion}' ({req.Cliente.TipoDocumento} {req.Cliente.NroDocumento})");
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "No se pudo modificar el cliente.";
                ex.Handle(this);
            }

            return res;
        }

        public ResClienteEliminar Eliminar(ReqClienteEliminar req)
        {
            ResClienteEliminar res = new ResClienteEliminar();

            using (var context = BusinessFactory.UnitOfWork.Create())
            {
                var cliente = context.Repositories.ClienteRepository.GetById(req.Id);

                context.Repositories.ClienteRepository.Remove(req.Id);
                context.SaveChanges();
                res.Success = true;
                res.Message = "Cliente eliminado exitosamente.";

                BitacoraService.Registrar(req.Sesion, E_ModulosBitacora.Clientes, E_AccionesBitacora.Baja,
                    $"Cliente '{cliente?.Descripcion}' ({cliente?.TipoDocumento} {cliente?.NroDocumento})");
            }

            return res;
        }

        public ResClienteRestaurar Restaurar(ReqClienteRestaurar req)
        {
            ResClienteRestaurar res = new ResClienteRestaurar();

            try
            {
                using (var context = BusinessFactory.UnitOfWork.Create())
                {
                    var clientes = context.Repositories.ClienteRepository.GetAll();
                    var cliente = clientes.FirstOrDefault(c => c.IdCliente == req.Id);

                    if (cliente == null)
                    {
                        res.Success = false;
                        res.Message = "Cliente no encontrado.";
                        return res;
                    }

                    // Mientras estuvo eliminado pudo haberse cargado otro cliente con el mismo documento.
                    string error = ValidarUnicidad(cliente, clientes);
                    if (error != null)
                    {
                        res.Success = false;
                        res.Message = error;
                        return res;
                    }

                    context.Repositories.ClienteRepository.Restore(req.Id);
                    context.SaveChanges();
                    res.Success = true;
                    res.Message = "Cliente restaurado exitosamente.";

                    BitacoraService.Registrar(req.Sesion, E_ModulosBitacora.Clientes, E_AccionesBitacora.Restauracion,
                        $"Cliente '{cliente.Descripcion}' ({cliente.TipoDocumento} {cliente.NroDocumento})");
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "No se pudo restaurar el cliente.";
                ex.Handle(this);
            }

            return res;
        }

        #region "VALIDACIONES"

        /// <summary>
        /// Documento (tipo + número) único contra todos los clientes, activos e inactivos, salvo el propio.
        /// Un cliente sin número de documento no se valida. Devuelve el mensaje de error, o null si no hay conflicto.
        /// </summary>
        private static string ValidarUnicidad(Cliente cliente, List<Cliente> clientes)
        {
            string documento = NormalizarDocumento(cliente.NroDocumento);
            if (documento.Length == 0)
                return null;

            bool repetido = clientes.Any(c =>
                c.IdCliente != cliente.IdCliente &&
                c.TipoDocumento == cliente.TipoDocumento &&
                NormalizarDocumento(c.NroDocumento) == documento);

            return repetido ? "El documento ingresado ya existe" : null;
        }

        /// <summary>
        /// Sólo para comparar: ignora puntos, guiones, espacios y mayúsculas ("45.238.802" = "45238802").
        /// El documento se guarda tal como se ingresó.
        /// </summary>
        private static string NormalizarDocumento(string documento)
        {
            return new string((documento ?? string.Empty)
                .Where(c => c != '.' && c != '-' && !char.IsWhiteSpace(c))
                .ToArray())
                .ToUpperInvariant();
        }

        /// <summary>
        /// La lista de precios por defecto es opcional; si se indica, tiene que existir y estar activa.
        /// Puede no estar vigente hoy: en ese caso el POS usa la predeterminada.
        /// </summary>
        private static string ValidarListaPrecio(Cliente cliente, IListaPreciosRepository listas)
        {
            if (!cliente.IdListaPrecio.HasValue)
                return null;

            var lista = listas.GetById(cliente.IdListaPrecio.Value);
            return lista == null || lista.Estado != E_Estados.Activo
                ? "La lista de precios seleccionada no existe o está eliminada."
                : null;
        }

        #endregion
    }
}
