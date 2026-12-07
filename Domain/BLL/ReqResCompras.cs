using Domain.DTOs;
using Services.Domain;
using Services.Domain.BLL.Base;
using System;
using System.Collections.Generic;

namespace Domain.BLL
{
    #region "OBTENER LISTA"
    public class ReqComprasObtener : ReqBase
    {
        public ReqComprasObtener(GlobalCliente sesion) : base(sesion) { }
    }

    public class ResComprasObtener : ResBase
    {
        public List<CompraDTO> Compras { get; set; }
    }
    #endregion

    #region "OBTENER DETALLE"
    public class ReqCompraObtener : ReqBase
    {
        public ReqCompraObtener(GlobalCliente sesion) : base(sesion) { }
        public Guid Id { get; set; }
    }

    public class ResCompraObtener : ResBase
    {
        public CompraDTO Compra { get; set; }
    }
    #endregion

    #region "INSERTAR"
    public class ReqCompraInsertar : ReqBase
    {
        public ReqCompraInsertar(GlobalCliente sesion) : base(sesion) { }
        public CompraDTO Compra { get; set; }
    }

    public class ResCompraInsertar : ResBase
    {
        public CompraDTO Compra { get; set; }
    }
    #endregion

    #region "MODIFICAR"
    public class ReqCompraModificar : ReqBase
    {
        public ReqCompraModificar(GlobalCliente sesion) : base(sesion) { }
        public CompraDTO Compra { get; set; }
    }

    public class ResCompraModificar : ResBase
    {
    }
    #endregion

    #region "ENVIAR"
    public class ReqCompraEnviar : ReqBase
    {
        public ReqCompraEnviar(GlobalCliente sesion) : base(sesion) { }
        public Guid Id { get; set; }
    }

    public class ResCompraEnviar : ResBase
    {
    }
    #endregion

    #region "ANULAR"
    public class ReqCompraAnular : ReqBase
    {
        public ReqCompraAnular(GlobalCliente sesion) : base(sesion) { }
        public Guid Id { get; set; }
    }

    public class ResCompraAnular : ResBase
    {
    }
    #endregion
}
