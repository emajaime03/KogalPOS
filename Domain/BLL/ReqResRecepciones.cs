using Domain.DTOs;
using Services.Domain;
using Services.Domain.BLL.Base;
using System;
using System.Collections.Generic;

namespace Domain.BLL
{
    #region "OBTENER LISTA"
    public class ReqRecepcionesObtener : ReqBase
    {
        public ReqRecepcionesObtener(GlobalCliente sesion) : base(sesion) { }
    }

    public class ResRecepcionesObtener : ResBase
    {
        public List<RecepcionDTO> Recepciones { get; set; }
    }
    #endregion

    #region "OBTENER DETALLE"
    public class ReqRecepcionObtener : ReqBase
    {
        public ReqRecepcionObtener(GlobalCliente sesion) : base(sesion) { }
        public Guid Id { get; set; }
    }

    public class ResRecepcionObtener : ResBase
    {
        public RecepcionDTO Recepcion { get; set; }
    }
    #endregion

    #region "COMPRAS A RECIBIR"
    public class ReqComprasARecibirObtener : ReqBase
    {
        public ReqComprasARecibirObtener(GlobalCliente sesion) : base(sesion) { }
    }

    public class ResComprasARecibirObtener : ResBase
    {
        public List<CompraDTO> Compras { get; set; }
    }
    #endregion

    #region "CONFIRMAR RECEPCION"
    public class ReqRecepcionConfirmar : ReqBase
    {
        public ReqRecepcionConfirmar(GlobalCliente sesion) : base(sesion) { }
        public Guid IdCompra { get; set; }
        public string Observaciones { get; set; }
        public List<RecepcionItemDTO> Items { get; set; }
    }

    public class ResRecepcionConfirmar : ResBase
    {
        public int NroRecepcion { get; set; }
    }
    #endregion

    #region "ANULAR RECEPCION"
    public class ReqRecepcionAnular : ReqBase
    {
        public ReqRecepcionAnular(GlobalCliente sesion) : base(sesion) { }
        public Guid Id { get; set; }
    }

    public class ResRecepcionAnular : ResBase
    {
    }
    #endregion
}
