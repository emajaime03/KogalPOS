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
    public sealed class ProveedoresBLL
    {
        #region Singleton
        private readonly static ProveedoresBLL _instance = new ProveedoresBLL();

        public static ProveedoresBLL Current
        {
            get { return _instance; }
        }

        private ProveedoresBLL()
        {
        }
        #endregion

        public ResProveedoresObtener ObtenerLista(ReqProveedoresObtener req)
        {
            ResProveedoresObtener res = new ResProveedoresObtener();

            using (var context = BusinessFactory.UnitOfWork.Create(useTransaction: false))
            {
                res.Proveedores = context.Repositories.ProveedorRepository.GetAll();
                res.Success = true;
            }

            return res;
        }

        public ResProveedorObtener Obtener(ReqProveedorObtener req)
        {
            ResProveedorObtener res = new ResProveedorObtener();

            using (var context = BusinessFactory.UnitOfWork.Create(useTransaction: false))
            {
                res.Proveedor = context.Repositories.ProveedorRepository.GetById(req.Id);
                res.Success = res.Proveedor != null;

                if (!res.Success)
                    res.Message = "Proveedor no encontrado.";
            }

            return res;
        }

        public ResProveedorInsertar Insertar(ReqProveedorInsertar req)
        {
            ResProveedorInsertar res = new ResProveedorInsertar();

            try
            {
                req.Proveedor.Cuit = NormalizarCuit(req.Proveedor.Cuit);

                string error = ValidarCuit(req.Proveedor.Cuit);
                if (error != null)
                {
                    res.Success = false;
                    res.Message = error;
                    return res;
                }

                req.Proveedor.IdProveedor = Guid.NewGuid();
                req.Proveedor.Estado = E_Estados.Activo;

                using (var context = BusinessFactory.UnitOfWork.Create())
                {
                    error = ValidarUnicidad(req.Proveedor, context.Repositories.ProveedorRepository.GetAll());
                    if (error != null)
                    {
                        res.Success = false;
                        res.Message = error;
                        return res;
                    }

                    context.Repositories.ProveedorRepository.Add(req.Proveedor);
                    context.SaveChanges();
                    res.Success = true;
                    res.Message = "Proveedor creado exitosamente.";

                    BitacoraService.Registrar(req.Sesion, E_ModulosBitacora.Proveedores, E_AccionesBitacora.Alta,
                        $"Proveedor '{req.Proveedor.Descripcion}' (CUIT {req.Proveedor.Cuit})");
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "No se pudo crear el proveedor.";
                ex.Handle(this);
            }

            return res;
        }

        public ResProveedorModificar Modificar(ReqProveedorModificar req)
        {
            ResProveedorModificar res = new ResProveedorModificar();

            try
            {
                req.Proveedor.Cuit = NormalizarCuit(req.Proveedor.Cuit);

                string error = ValidarCuit(req.Proveedor.Cuit);
                if (error != null)
                {
                    res.Success = false;
                    res.Message = error;
                    return res;
                }

                using (var context = BusinessFactory.UnitOfWork.Create())
                {
                    error = ValidarUnicidad(req.Proveedor, context.Repositories.ProveedorRepository.GetAll());
                    if (error != null)
                    {
                        res.Success = false;
                        res.Message = error;
                        return res;
                    }

                    context.Repositories.ProveedorRepository.Update(req.Proveedor);
                    context.SaveChanges();
                    res.Success = true;
                    res.Message = "Proveedor modificado exitosamente.";

                    BitacoraService.Registrar(req.Sesion, E_ModulosBitacora.Proveedores, E_AccionesBitacora.Modificacion,
                        $"Proveedor '{req.Proveedor.Descripcion}' (CUIT {req.Proveedor.Cuit})");
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "No se pudo modificar el proveedor.";
                ex.Handle(this);
            }

            return res;
        }

        public ResProveedorEliminar Eliminar(ReqProveedorEliminar req)
        {
            ResProveedorEliminar res = new ResProveedorEliminar();

            using (var context = BusinessFactory.UnitOfWork.Create())
            {
                var proveedor = context.Repositories.ProveedorRepository.GetById(req.Id);

                context.Repositories.ProveedorRepository.Remove(req.Id);
                context.SaveChanges();
                res.Success = true;
                res.Message = "Proveedor eliminado exitosamente.";

                BitacoraService.Registrar(req.Sesion, E_ModulosBitacora.Proveedores, E_AccionesBitacora.Baja,
                    $"Proveedor '{proveedor?.Descripcion}' (CUIT {proveedor?.Cuit})");
            }

            return res;
        }

        public ResProveedorRestaurar Restaurar(ReqProveedorRestaurar req)
        {
            ResProveedorRestaurar res = new ResProveedorRestaurar();

            try
            {
                using (var context = BusinessFactory.UnitOfWork.Create())
                {
                    var proveedores = context.Repositories.ProveedorRepository.GetAll();
                    var proveedor = proveedores.FirstOrDefault(p => p.IdProveedor == req.Id);

                    if (proveedor == null)
                    {
                        res.Success = false;
                        res.Message = "Proveedor no encontrado.";
                        return res;
                    }

                    // Mientras estuvo eliminado pudo haberse cargado otro proveedor con el mismo email o CUIT.
                    string error = ValidarUnicidad(proveedor, proveedores);
                    if (error != null)
                    {
                        res.Success = false;
                        res.Message = error;
                        return res;
                    }

                    context.Repositories.ProveedorRepository.Restore(req.Id);
                    context.SaveChanges();
                    res.Success = true;
                    res.Message = "Proveedor restaurado exitosamente.";

                    BitacoraService.Registrar(req.Sesion, E_ModulosBitacora.Proveedores, E_AccionesBitacora.Restauracion,
                        $"Proveedor '{proveedor.Descripcion}' (CUIT {proveedor.Cuit})");
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "No se pudo restaurar el proveedor.";
                ex.Handle(this);
            }

            return res;
        }

        #region "VALIDACIONES"

        /// <summary>
        /// Deja sólo los dígitos del CUIT (el usuario puede ingresarlo con guiones o espacios).
        /// </summary>
        private static string NormalizarCuit(string cuit)
        {
            return new string((cuit ?? string.Empty).Where(char.IsDigit).ToArray());
        }

        /// <summary>
        /// El CUIT es obligatorio y debe tener 11 dígitos con dígito verificador válido (módulo 11).
        /// Devuelve el mensaje de error, o null si es válido.
        /// </summary>
        private static string ValidarCuit(string cuit)
        {
            if (string.IsNullOrEmpty(cuit))
                return "El CUIT es obligatorio.";

            if (cuit.Length != 11)
                return "El CUIT ingresado no es válido.";

            int[] pesos = { 5, 4, 3, 2, 7, 6, 5, 4, 3, 2 };
            int suma = 0;
            for (int i = 0; i < pesos.Length; i++)
                suma += (cuit[i] - '0') * pesos[i];

            int verificador = 11 - (suma % 11);
            if (verificador == 11)
                verificador = 0;

            // Un resultado de 10 no corresponde a ningún dígito: el CUIT es inválido.
            if (verificador == 10 || verificador != cuit[10] - '0')
                return "El CUIT ingresado no es válido.";

            return null;
        }

        /// <summary>
        /// Email (sin distinguir mayúsculas ni espacios) y CUIT únicos contra todos los proveedores,
        /// activos e inactivos, salvo el propio. Devuelve el mensaje de error, o null si no hay conflicto.
        /// </summary>
        private static string ValidarUnicidad(Proveedor proveedor, List<Proveedor> proveedores)
        {
            var otros = proveedores.Where(p => p.IdProveedor != proveedor.IdProveedor).ToList();

            string email = NormalizarEmail(proveedor.Email);
            if (email.Length > 0 && otros.Any(p => NormalizarEmail(p.Email) == email))
                return "Ya existe un proveedor con ese email.";

            string cuit = NormalizarCuit(proveedor.Cuit);
            if (cuit.Length > 0 && otros.Any(p => NormalizarCuit(p.Cuit) == cuit))
                return "Ya existe un proveedor con ese CUIT.";

            return null;
        }

        private static string NormalizarEmail(string email)
        {
            return (email ?? string.Empty).Trim().ToLowerInvariant();
        }

        #endregion
    }
}
