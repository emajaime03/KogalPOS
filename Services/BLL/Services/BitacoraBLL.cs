using Services.DAL.Factories;
using Services.Domain;
using Services.Domain.BLL;
using Services.Domain.Enums;
using Services.Facade;
using Services.Facade.Extensions;
using System;
using System.Diagnostics;

namespace Services.BLL.Services
{
    /// <summary>
    /// Bitácora de actividad de los usuarios, en la tabla Bitacora de kogalpos_services.
    /// Los errores técnicos y las excepciones NO van acá: siguen en el log .txt (LoggerService),
    /// porque tienen que poder registrarse aunque la base no esté disponible.
    /// </summary>
    public class BitacoraBLL
    {
        #region "SINGLETON"
        private readonly static BitacoraBLL _instance = new BitacoraBLL();

        public static BitacoraBLL Current
        {
            get
            {
                return _instance;
            }
        }

        private BitacoraBLL()
        {
        }
        #endregion

        #region "REGISTRAR"
        /// <summary>
        /// Registra una entrada. Nunca lanza excepciones: si no se puede escribir en la base,
        /// la entrada y el error quedan en el log .txt y la operación que la originó sigue.
        /// </summary>
        public void Registrar(string usuario, E_ModulosBitacora modulo, E_AccionesBitacora accion, string detalle, TraceLevel nivel)
        {
            var bitacora = new Bitacora
            {
                Usuario = string.IsNullOrWhiteSpace(usuario) ? "Sistema" : usuario.Trim(),
                Modulo = modulo,
                Accion = accion,
                Nivel = nivel,
                Detalle = detalle ?? string.Empty
            };

            try
            {
                using (var context = ApplicationFactory.UnitOfWork.Create())
                {
                    context.Repositories.BitacoraRepository.Add(bitacora);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                try
                {
                    ex.Handle(this);
                    LoggerService.WriteLog(new Log(
                        $"[Bitácora no registrada] {bitacora.Modulo} / {bitacora.Accion}: {bitacora.Detalle}",
                        bitacora.Usuario,
                        nivel));
                }
                catch
                {
                    // El registro de actividad no puede romper la operación de negocio.
                }
            }
        }
        #endregion

        #region "BUSCAR"
        public ResBitacoraBuscar Buscar(ReqBitacoraBuscar req)
        {
            ResBitacoraBuscar res = new ResBitacoraBuscar();

            if (req.FechaDesde.Date > req.FechaHasta.Date)
            {
                res.Success = false;
                res.Message = "La fecha desde no puede ser posterior a la fecha hasta.";
                return res;
            }

            try
            {
                using (var context = ApplicationFactory.UnitOfWork.Create(false))
                {
                    // Días completos: hasta el final del día "hasta" (límite exclusivo).
                    res.Registros = context.Repositories.BitacoraRepository.Buscar(
                        req.FechaDesde.Date,
                        req.FechaHasta.Date.AddDays(1),
                        req.Usuario,
                        req.Modulo,
                        req.Nivel,
                        req.Texto);
                }
            }
            catch (Exception ex)
            {
                res.Success = false;
                res.Message = "No se pudo consultar la bitácora.";
                ex.Handle(this);
            }

            return res;
        }
        #endregion
    }
}
