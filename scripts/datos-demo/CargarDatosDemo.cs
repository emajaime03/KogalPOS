/*
===============================================================================
 KogalPOS - Carga de datos de demostración
===============================================================================
 Carga los datos llamando a las BLL de las DLL compiladas (UI\bin\Debug), sin
 INSERT directos: stock, numeración, DVH de usuarios y bitácora quedan como
 los deja la aplicación. Cada operación la hace el usuario que corresponde a
 su rol (inicia sesión con UsuarioBLL.Login), así la bitácora muestra quién
 hizo qué.

 Las fechas son las que ponen las BLL (la fecha y hora de la carga).

 La generación es determinística (semilla fija): regenerar da los mismos datos.
 No se ejecuta solo: lo compila y ejecuta cargar-datos-demo.ps1, después de
 correr sql\datos-demo-limpiar.sql.
===============================================================================
*/

using BLL.Services;
using Domain;
using Domain.BLL;
using Domain.DTOs;
using Domain.Enums;
using Services.BLL.Services;
using Services.Domain;
using Services.Domain.BLL;
using Services.Domain.BLL.Base;
using Services.Domain.Enums;
using Services.Facade;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace KogalPOS.DatosDemo
{
    internal static class CargarDatosDemo
    {
        #region "PROPIEDADES"
        private const string ClaveDemo = "1234";
        private const string UsuarioAdmin = "emajaime073@gmail.com";
        private const int CantidadVentas = 400;
        private const int CantidadAnuladas = 12;
        // A partir de esta venta Martín ya no vende: el Admin lo da de baja.
        private const int VentaBajaMartin = 150;

        private static readonly Random Azar = new Random(2026);

        private static GlobalClientePOS _admin, _lucia, _martin, _diego, _sofia, _carlos;

        private static readonly Dictionary<string, Guid> Catalogos = new Dictionary<string, Guid>();
        private static readonly List<ArticuloDemo> Articulos = new List<ArticuloDemo>();
        private static readonly List<ProveedorDemo> Proveedores = new List<ProveedorDemo>();
        private static readonly List<ClienteDemo> Clientes = new List<ClienteDemo>();
        private static Guid _listaGeneral, _listaMayorista, _listaPromo;
        private static readonly Dictionary<Guid, Dictionary<Guid, decimal>> Precios = new Dictionary<Guid, Dictionary<Guid, decimal>>();

        // Stock esperado, llevado en memoria para no vender lo que no hay (como el POS).
        private static readonly Dictionary<Guid, decimal> Stock = new Dictionary<Guid, decimal>();

        private class ArticuloDemo
        {
            public Guid Id; public string Codigo, Descripcion, Catalogo;
            public decimal Precio; public int Popularidad;
        }
        private class ProveedorDemo { public Guid Id; public string Nombre; public string[] Catalogos; }
        private class ClienteDemo { public Guid Id; public string Nombre; public Guid? Lista; public int Peso; public bool Mayorista; }
        #endregion

        #region "INICIO"
        private static int Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            try
            {
                Seguridad();
                Inventario();
                Compras(etapa: 1);
                ListasYClientes();
                Ventas(1, VentaBajaMartin - 1);
                AjustesPosteriores();
                Compras(etapa: 2);
                BajaDeMartin();
                Ventas(VentaBajaMartin, CantidadVentas);
                Compras(etapa: 3);
                BajasFinales();
                CerrarSesiones();
                Verificar();
                Console.WriteLine("Carga terminada.");
                return 0;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR: " + ex);
                Console.ResetColor();
                return 1;
            }
        }
        #endregion

        #region "SEGURIDAD"
        private static void Seguridad()
        {
            _admin = Login(UsuarioAdmin);

            var familias = FamiliasBLL.Current.ObtenerLista(new ReqFamiliasObtener(_admin)).Familias;
            Guid Familia(string nombre) => familias.First(f => f.Descripcion == nombre).Id;

            var patentes = PatentesBLL.Current.Obtener(new ReqPatentesObtener(_admin)).Patentes;
            Guid Patente(E_Patentes p) => patentes.First(x => x.DataKey == p).Id;

            var resGerencia = FamiliasBLL.Current.Insertar(new ReqFamiliaInsertar(_admin)
            {
                Familia = new Familia { Descripcion = "Gerencia" },
                FamiliasHijosIds = new List<Guid> { Familia("Ventas"), Familia("Compras"), Familia("Inventario") },
                PatentesIds = new List<Guid>
                {
                    Patente(E_Patentes.ReporteVentas), Patente(E_Patentes.ReporteClientes),
                    Patente(E_Patentes.ReporteProveedores), Patente(E_Patentes.ReporteStock),
                    Patente(E_Patentes.Bitacora)
                }
            });
            Ok(resGerencia, "familia Gerencia");

            CrearUsuario("lucia.gomez@kogal.com", Familia("Ventas"));
            CrearUsuario("martin.ruiz@kogal.com", Familia("Ventas"));
            CrearUsuario("diego.fernandez@kogal.com", Familia("Compras"));
            CrearUsuario("sofia.herrera@kogal.com", Familia("Inventario"));
            CrearUsuario("carlos.medina@kogal.com", resGerencia.Familia.Id);

            _lucia = Login("lucia.gomez@kogal.com");
            _martin = Login("martin.ruiz@kogal.com");
            _diego = Login("diego.fernandez@kogal.com");
            _sofia = Login("sofia.herrera@kogal.com");
            _carlos = Login("carlos.medina@kogal.com");

            // Un intento con la clave equivocada, para que la bitácora tenga un login fallido.
            UsuarioBLL.Current.Login(new ReqUsuarioLogin(new GlobalClientePOS())
            { Username = "lucia.gomez@kogal.com", Password = CryptographyService.Hash("12345") });

            Console.WriteLine("Seguridad: familia Gerencia y 5 usuarios.");
        }

        private static void CrearUsuario(string userName, Guid familia)
        {
            var res = UsuarioBLL.Current.Insertar(new ReqUsuarioInsertar(_admin)
            {
                Usuario = new Usuario { UserName = userName, Password = ClaveDemo },
                FamiliasIds = new List<Guid> { familia },
                PatentesIds = new List<Guid>()
            }, _admin);
            Ok(res, "usuario " + userName);
        }

        private static GlobalClientePOS Login(string userName)
        {
            var sesion = new GlobalClientePOS();
            var res = UsuarioBLL.Current.Login(new ReqUsuarioLogin(sesion) { Username = userName, Password = CryptographyService.Hash(ClaveDemo) });
            Ok(res, "login de " + userName);
            sesion.UsuarioLogin = res.Usuario;
            return sesion;
        }

        private static void BajaDeMartin()
        {
            Ok(UsuarioBLL.Current.Eliminar(new ReqUsuarioEliminar(_admin) { Id = _martin.UsuarioLogin.IdUsuario }, _admin),
               "baja de martin.ruiz");
            UsuarioBLL.Current.CerrarSesion(_martin.UsuarioLogin.UserName);

            // Intenta entrar después de la baja: la bitácora registra el intento de un usuario inactivo.
            var res = UsuarioBLL.Current.Login(new ReqUsuarioLogin(new GlobalClientePOS())
            { Username = "martin.ruiz@kogal.com", Password = CryptographyService.Hash(ClaveDemo) });
            if (res.Success && res.Usuario != null)
                throw new Exception("martin.ruiz pudo iniciar sesión estando inactivo.");

            Console.WriteLine("Martín Ruiz dado de baja.");
        }

        private static void CerrarSesiones()
        {
            foreach (var s in new[] { _lucia, _diego, _sofia, _carlos, _admin })
                UsuarioBLL.Current.CerrarSesion(s.UsuarioLogin.UserName);
        }
        #endregion

        #region "INVENTARIO (catálogos, artículos, inventario inicial)"
        private static void Inventario()
        {
            foreach (var nombre in new[] { "Bebidas", "Golosinas", "Almacén", "Librería", "Limpieza y Perfumería" })
            {
                var res = CatalogosBLL.Current.Insertar(new ReqCatalogoInsertar(_sofia)
                {
                    Catalogo = new Catalogo { Descripcion = nombre },
                    IdsArticulos = new List<Guid>()
                });
                Ok(res, "catálogo " + nombre);
                Catalogos[nombre] = res.Catalogo.IdCatalogo;
            }

            // Código, descripción, catálogo, precio de lista General, popularidad (peso en las ventas).
            var datos = new object[,]
            {
                { "BEB001", "Gaseosa cola 500 ml",              "Bebidas", 1800m, 10 },
                { "BEB002", "Gaseosa cola 2,25 L",              "Bebidas", 4200m,  6 },
                { "BEB003", "Agua mineral sin gas 500 ml",      "Bebidas", 1100m,  9 },
                { "BEB004", "Agua saborizada pomelo 1,5 L",     "Bebidas", 2300m,  5 },
                { "BEB005", "Jugo de naranja 1 L",              "Bebidas", 2600m,  3 },
                { "BEB006", "Bebida energizante 473 ml",        "Bebidas", 2900m,  4 },
                { "BEB007", "Cerveza rubia lata 473 ml",        "Bebidas", 2400m,  6 },
                { "GOL001", "Alfajor triple chocolate",         "Golosinas", 1500m, 9 },
                { "GOL002", "Alfajor simple de dulce de leche", "Golosinas",  900m, 8 },
                { "GOL003", "Chocolate con leche 100 g",        "Golosinas", 3200m, 4 },
                { "GOL004", "Caramelos masticables x 10",       "Golosinas",  600m, 5 },
                { "GOL005", "Chicles de menta x 10",            "Golosinas", 1000m, 6 },
                { "GOL006", "Turrón de maní",                   "Golosinas",  500m, 5 },
                { "ALM001", "Galletitas de agua 300 g",         "Almacén", 1700m, 5 },
                { "ALM002", "Galletitas dulces rellenas",       "Almacén", 2000m, 6 },
                { "ALM003", "Papas fritas 150 g",               "Almacén", 3300m, 5 },
                { "ALM004", "Yerba mate 1 kg",                  "Almacén", 5400m, 4 },
                { "ALM005", "Azúcar 1 kg",                      "Almacén", 1500m, 3 },
                { "ALM006", "Café molido 250 g",                "Almacén", 6200m, 2 },
                { "LIB001", "Cuaderno A4 rayado 80 hojas",      "Librería", 4500m, 2 },
                { "LIB002", "Lapicera azul",                    "Librería",  800m, 4 },
                { "LIB003", "Lápiz negro HB",                   "Librería",  500m, 3 },
                { "LIB004", "Resaltador amarillo",              "Librería", 1300m, 2 },
                { "LIB005", "Repuesto de hojas N° 3 x 96",      "Librería", 3800m, 2 },
                { "LIM001", "Detergente 750 ml",                "Limpieza y Perfumería", 2100m, 3 },
                { "LIM002", "Lavandina 1 L",                    "Limpieza y Perfumería", 1300m, 3 },
                { "LIM003", "Jabón de tocador 90 g",            "Limpieza y Perfumería", 1100m, 3 },
                { "LIM004", "Shampoo 400 ml",                   "Limpieza y Perfumería", 4800m, 2 },
                { "LIM005", "Papel higiénico x 4",              "Limpieza y Perfumería", 3100m, 4 },
                { "LIM006", "Pañuelos descartables x 10",       "Limpieza y Perfumería",  700m, 3 },
            };

            for (int i = 0; i < datos.GetLength(0); i++)
            {
                var a = new ArticuloDemo
                {
                    Codigo = (string)datos[i, 0], Descripcion = (string)datos[i, 1], Catalogo = (string)datos[i, 2],
                    Precio = (decimal)datos[i, 3], Popularidad = (int)datos[i, 4]
                };
                a.Id = InsertarArticulo(a.Codigo, a.Descripcion, a.Catalogo);
                Articulos.Add(a);
                Stock[a.Id] = 0;
            }

            // Inventario inicial: un ajuste de alta con todos los artículos.
            var inicial = Articulos.ToDictionary(a => a.Id, a => (decimal)(a.Popularidad * 8 + Azar.Next(4, 13) * 2));
            Ajuste(E_TipoMovimientoStock.Alta, inicial);

            Console.WriteLine($"Inventario: {Catalogos.Count} catálogos, {Articulos.Count} artículos e inventario inicial.");
        }

        private static Guid InsertarArticulo(string codigo, string descripcion, string catalogo)
        {
            var res = ArticulosBLL.Current.Insertar(new ReqArticuloInsertar(_sofia)
            {
                Articulo = new Articulo { Codigo = codigo, Descripcion = descripcion },
                IdsCatalogos = new List<Guid> { Catalogos[catalogo] }
            });
            Ok(res, "artículo " + codigo);
            return res.Articulo.IdArticulo;
        }

        private static Guid Ajuste(E_TipoMovimientoStock tipo, Dictionary<Guid, decimal> cantidades)
        {
            var dto = new MovimientoStockDTO
            {
                TipoMovimiento = tipo,
                Items = cantidades.Select(c => new MovimientoItemDTO { IdArticulo = c.Key, Cantidad = c.Value }).ToList()
            };
            var res = AjustesStockBLL.Current.Insertar(new ReqAjusteStockInsertar(_sofia) { Movimiento = dto });
            Ok(res, "ajuste de stock");
            foreach (var c in cantidades)
                Stock[c.Key] += tipo == E_TipoMovimientoStock.Alta ? c.Value : -c.Value;
            return res.Movimiento.IdMovimientoStock;
        }

        /// <summary>Ajustes del día a día: rotura, vencimiento, diferencia de conteo, faltante y uno cargado por error.</summary>
        private static void AjustesPosteriores()
        {
            Ajuste(E_TipoMovimientoStock.Baja, Cantidades(("BEB002", 2), ("LIM002", 1)));               // rotura
            Ajuste(E_TipoMovimientoStock.Baja, Cantidades(("GOL001", 3), ("BEB005", 2)));               // vencimiento
            Ajuste(E_TipoMovimientoStock.Alta, Cantidades(("LIB002", 4), ("LIB003", 2)));               // diferencia de conteo
            Ajuste(E_TipoMovimientoStock.Baja, Cantidades(("GOL003", 1), ("GOL005", 2)));               // faltante

            // Cargado por error y eliminado: la baja lógica revierte el stock.
            var idErroneo = Ajuste(E_TipoMovimientoStock.Alta, Cantidades(("ALM004", 50)));
            Ok(AjustesStockBLL.Current.Eliminar(new ReqAjusteStockEliminar(_sofia) { Id = idErroneo }), "baja de ajuste");
            Stock[Art("ALM004").Id] -= 50;

            Console.WriteLine("Ajustes de stock: 5 más, uno de ellos eliminado.");
        }

        private static Dictionary<Guid, decimal> Cantidades(params (string codigo, decimal cantidad)[] items)
            => items.ToDictionary(i => Art(i.codigo).Id, i => i.cantidad);

        private static ArticuloDemo Art(string codigo) => Articulos.First(a => a.Codigo == codigo);
        #endregion

        #region "COMPRAS (proveedores, órdenes y recepciones)"
        private static void Compras(int etapa)
        {
            if (etapa == 1)
            {
                CrearProveedor("Distribuidora del Sur SA", "30", 71234560, "pedidos@distribuidoradelsur.com.ar", "1145236987", "Bebidas", "Almacén");
                CrearProveedor("Golosinas Norte SRL", "30", 70985431, "ventas@golosinasnorte.com.ar", "3814562398", "Golosinas");
                CrearProveedor("Bebidas Cuyo SA", "30", 69874125, "comercial@bebidascuyo.com.ar", "2614789632", "Bebidas");
                CrearProveedor("Mayorista Librería Rivadavia", "30", 71456982, "pedidos@libreriarivadavia.com.ar", "1149871236", "Librería");
                CrearProveedor("Limpieza Total SRL", "33", 70321458, "ventas@limpiezatotal.com.ar", "3415896321", "Limpieza y Perfumería");
                CrearProveedor("Almacén Mayorista Pampa SA", "30", 70654789, "pedidos@mayoristapampa.com.ar", "2214563217", "Almacén");

                // Primera reposición: 5 órdenes recibidas completas.
                RecibirCompleta(Ordenar("Bebidas Cuyo SA", "Reposición semanal de bebidas"));
                RecibirCompleta(Ordenar("Golosinas Norte SRL", "Pedido de golosinas"));
                RecibirCompleta(Ordenar("Almacén Mayorista Pampa SA", "Reposición de almacén"));
                RecibirCompleta(Ordenar("Limpieza Total SRL", "Reposición de limpieza"));
                var libreria = Ordenar("Mayorista Librería Rivadavia", "Pedido de librería");
                // Esta recepción se carga mal, se anula (vuelve a Enviada) y se recibe de nuevo.
                var idRecepcion = Recibir(libreria, 1m, "Cantidades cargadas por error");
                Ok(RecepcionesBLL.Current.Anular(new ReqRecepcionAnular(_diego) { Id = idRecepcion }), "anular recepción");
                foreach (var it in libreria.Items) Stock[it.IdArticulo] -= it.Cantidad;
                Recibir(libreria, 1m, "");
            }
            else if (etapa == 2)
            {
                RecibirCompleta(Ordenar("Bebidas Cuyo SA", "Reposición semanal de bebidas"));
                RecibirCompleta(Ordenar("Distribuidora del Sur SA", "Pedido quincenal"));
                RecibirCompleta(Ordenar("Golosinas Norte SRL", "Pedido de golosinas"));
                Recibir(Ordenar("Almacén Mayorista Pampa SA", "Reposición de almacén"), 0.6m,
                    "Entrega incompleta: el proveedor no tenía todo el pedido");
                Recibir(Ordenar("Distribuidora del Sur SA", "Pedido de bebidas y almacén"), 0.5m,
                    "Entrega incompleta: faltaron artículos");
            }
            else
            {
                RecibirCompleta(Ordenar("Bebidas Cuyo SA", "Reposición semanal de bebidas"));
                RecibirCompleta(Ordenar("Limpieza Total SRL", "Reposición de limpieza"));
                Recibir(Ordenar("Golosinas Norte SRL", "Pedido para las fiestas"), 0.7m,
                    "Entrega incompleta: llegó parte del pedido");

                // Enviada al proveedor y todavía sin recibir.
                Ordenar("Bebidas Cuyo SA", "Pedido para las fiestas");
                // Pendiente: armada pero sin enviar.
                Ordenar("Mayorista Librería Rivadavia", "Útiles para el inicio de clases", enviar: false);
                // Anulada antes de enviarse.
                var anulada = Ordenar("Almacén Mayorista Pampa SA", "Pedido duplicado", enviar: false);
                Ok(ComprasBLL.Current.Anular(new ReqCompraAnular(_diego) { Id = anulada.IdCompra }), "anular compra");
            }
            Console.WriteLine($"Compras, etapa {etapa}: hecha.");
        }

        private static void CrearProveedor(string nombre, string prefijo, int numero, string email, string celular, params string[] catalogos)
        {
            var proveedor = new Proveedor { Descripcion = nombre, Cuit = Cuit(prefijo, numero), Email = email, Celular = celular };
            var res = ProveedoresBLL.Current.Insertar(new ReqProveedorInsertar(_diego) { Proveedor = proveedor });
            Ok(res, "proveedor " + nombre);
            // La respuesta no trae el proveedor: la BLL asigna el Id sobre el objeto del pedido.
            Proveedores.Add(new ProveedorDemo { Id = proveedor.IdProveedor, Nombre = nombre, Catalogos = catalogos });
        }

        /// <summary>CUIT con dígito verificador módulo 11 válido. Si el resultado da 10 (inválido), prueba el número siguiente.</summary>
        private static string Cuit(string prefijo, int numero)
        {
            int[] pesos = { 5, 4, 3, 2, 7, 6, 5, 4, 3, 2 };
            while (true)
            {
                string base10 = prefijo + numero.ToString("00000000");
                int suma = 0;
                for (int i = 0; i < 10; i++) suma += (base10[i] - '0') * pesos[i];
                int dv = 11 - (suma % 11);
                if (dv == 11) dv = 0;
                if (dv != 10) return base10 + dv;
                numero++;
            }
        }

        private static CompraDTO Ordenar(string proveedor, string observaciones, bool enviar = true)
        {
            var prov = Proveedores.First(p => p.Nombre == proveedor);
            var candidatos = Articulos.Where(a => prov.Catalogos.Contains(a.Catalogo)).OrderBy(a => Azar.Next()).ToList();
            var elegidos = candidatos.Take(Math.Min(candidatos.Count, Azar.Next(3, 7)));

            var compra = new CompraDTO
            {
                IdProveedor = prov.Id,
                Observaciones = observaciones,
                Items = elegidos.Select(a => new CompraItemDTO
                {
                    IdArticulo = a.Id,
                    Cantidad = 12 * Azar.Next(1, 3 + a.Popularidad / 2),
                    // Costo: alrededor del 60 % del precio de venta.
                    PrecioUnitario = Math.Round(a.Precio * (0.55m + Azar.Next(0, 10) / 100m) / 10m) * 10m
                }).ToList()
            };
            var res = ComprasBLL.Current.Insertar(new ReqCompraInsertar(_diego) { Compra = compra });
            Ok(res, "orden de compra a " + proveedor);

            if (enviar)
                Ok(ComprasBLL.Current.Enviar(new ReqCompraEnviar(_diego) { Id = res.Compra.IdCompra }), "enviar compra");
            return res.Compra;
        }

        private static void RecibirCompleta(CompraDTO compra) => Recibir(compra, 1m, "");

        /// <summary>Recibe la orden. Con proporción menor a 1, algunas líneas llegan incompletas o no llegan.</summary>
        private static Guid Recibir(CompraDTO compra, decimal proporcion, string observaciones)
        {
            var items = compra.Items.Select((it, i) =>
            {
                decimal cantidad = it.Cantidad;
                if (proporcion < 1m)
                    cantidad = i % 3 == 2 ? 0 : Math.Floor(it.Cantidad * proporcion);
                return new RecepcionItemDTO { IdArticulo = it.IdArticulo, CantidadPedida = it.Cantidad, Cantidad = cantidad };
            }).ToList();

            var res = RecepcionesBLL.Current.Confirmar(new ReqRecepcionConfirmar(_diego)
            { IdCompra = compra.IdCompra, Observaciones = observaciones, Items = items });
            Ok(res, "recepción de la orden " + compra.NroCompra);
            foreach (var it in items) Stock[it.IdArticulo] += it.Cantidad;

            var recepciones = RecepcionesBLL.Current.ObtenerLista(new ReqRecepcionesObtener(_diego)).Recepciones;
            return recepciones.First(r => r.NroRecepcion == res.NroRecepcion).IdRecepcion;
        }
        #endregion

        #region "LISTAS DE PRECIOS Y CLIENTES"
        private static void ListasYClientes()
        {
            _listaGeneral = CrearLista("General", true, new DateTime(2026, 9, 1), null, Articulos, 1m);
            _listaMayorista = CrearLista("Mayorista", false, new DateTime(2026, 9, 1), null, Articulos, 0.88m);
            var promo = Articulos.Where(a => new[] { "GOL001", "GOL003", "ALM004", "ALM006", "BEB005", "ALM002", "GOL002", "ALM001" }.Contains(a.Codigo));
            _listaPromo = CrearLista("Promo Invierno 2026", false, new DateTime(2026, 7, 1), new DateTime(2026, 9, 30), promo, 0.9m);

            // Nombre, tipo, documento, lista propia, peso en las compras, mayorista.
            CrearCliente("Ana López", E_TipoDocumento.DNI, "28456123", null, 6);
            CrearCliente("Jorge Castro", E_TipoDocumento.DNI, "31789456", _listaPromo, 3);
            CrearCliente("María Romero", E_TipoDocumento.DNI, "35124789", null, 5);
            CrearCliente("Pablo Díaz", E_TipoDocumento.DNI, "27963258", null, 4);
            CrearCliente("Laura Martínez", E_TipoDocumento.DNI, "33456987", null, 7);
            CrearCliente("Ricardo Pereyra", E_TipoDocumento.DNI, "24159753", null, 2);
            CrearCliente("Valeria Acosta", E_TipoDocumento.DNI, "38741852", null, 4);
            CrearCliente("Nicolás Torres", E_TipoDocumento.DNI, "40258963", null, 3);
            CrearCliente("Graciela Molina", E_TipoDocumento.DNI, "20369147", null, 5);
            CrearCliente("Hernán Suárez", E_TipoDocumento.DNI, "29874563", null, 2);
            CrearCliente("Rosa Benítez", E_TipoDocumento.DNI, "26547893", _listaMayorista, 4, true);
            CrearCliente("Federico Sosa", E_TipoDocumento.DNI, "36985214", null, 2);
            CrearCliente("Bar La Esquina SRL", E_TipoDocumento.CUIT, Cuit("30", 71589634), _listaMayorista, 4, true);
            CrearCliente("Escuela Primaria N° 23", E_TipoDocumento.CUIT, Cuit("30", 68451279), _listaMayorista, 2, true);
            CrearCliente("Club Atlético Barrio Norte", E_TipoDocumento.CUIT, Cuit("30", 69214785), _listaMayorista, 3, true);

            Console.WriteLine($"Listas de precios: 3 (una vencida). Clientes: {Clientes.Count}.");
        }

        private static Guid CrearLista(string nombre, bool predeterminada, DateTime desde, DateTime? hasta,
                                       IEnumerable<ArticuloDemo> articulos, decimal factor)
        {
            var precios = articulos.ToDictionary(a => a.Id, a => Math.Round(a.Precio * factor / 10m) * 10m);
            var res = ListasPreciosBLL.Current.Insertar(new ReqListaPrecioInsertar(_carlos)
            {
                ListaPrecio = new ListaPrecioDTO
                {
                    Descripcion = nombre, EsPredeterminada = predeterminada, VigenciaDesde = desde, VigenciaHasta = hasta,
                    Items = precios.Select(p => new ListaPrecioArticuloDTO { IdArticulo = p.Key, Precio = p.Value }).ToList()
                }
            });
            Ok(res, "lista " + nombre);
            Precios[res.ListaPrecio.IdListaPrecio] = precios;
            return res.ListaPrecio.IdListaPrecio;
        }

        private static void CrearCliente(string nombre, E_TipoDocumento tipo, string documento, Guid? lista, int peso, bool mayorista = false)
        {
            var res = ClientesBLL.Current.Insertar(new ReqClienteInsertar(_lucia)
            {
                Cliente = new Cliente { Descripcion = nombre, TipoDocumento = tipo, NroDocumento = documento, IdListaPrecio = lista }
            });
            Ok(res, "cliente " + nombre);
            Clientes.Add(new ClienteDemo { Id = res.Cliente.IdCliente, Nombre = nombre, Lista = lista, Peso = peso, Mayorista = mayorista });
        }
        #endregion

        #region "VENTAS"
        private static HashSet<int> _anular;

        private static void Ventas(int desde, int hasta)
        {
            if (_anular == null)
            {
                var azarAnul = new Random(23);
                _anular = new HashSet<int>();
                while (_anular.Count < CantidadAnuladas) _anular.Add(azarAnul.Next(5, CantidadVentas + 1));
            }

            int confirmadas = 0, anuladas = 0;
            for (int n = desde; n <= hasta; n++)
            {
                // Antes de la baja de Martín se reparten entre los dos vendedores; después vende Lucía.
                var vendedor = n < VentaBajaMartin && n % 5 >= 3 ? _martin : _lucia;

                ClienteDemo cliente = Azar.Next(100) < 60 ? null : Elegir(Clientes, c => c.Peso);
                // Como el POS: la lista del cliente si está vigente; si no, la predeterminada.
                Guid lista = cliente?.Lista == _listaMayorista ? _listaMayorista : _listaGeneral;

                var items = ArmarCarrito(lista, cliente != null && cliente.Mayorista);
                if (items.Count == 0) throw new Exception("No queda stock para armar la venta " + n + ".");

                decimal bruto = items.Sum(i => i.Cantidad * i.PrecioUnitario);
                decimal descuento = Azar.Next(100) < 8 ? Math.Round(bruto * Azar.Next(5, 11) / 100m / 10m) * 10m : 0m;
                decimal total = bruto - descuento;

                var forma = Elegir(new[] { E_FormaPago.Efectivo, E_FormaPago.Tarjeta, E_FormaPago.MercadoPago },
                                   f => f == E_FormaPago.Efectivo ? 45 : f == E_FormaPago.Tarjeta ? 25 : 30);
                decimal recibido = forma == E_FormaPago.Efectivo ? Math.Ceiling(total / 1000m) * 1000m : total;

                var res = VentasBLL.Current.ConfirmarVenta(new ReqVentaConfirmar(vendedor)
                {
                    Items = items,
                    IdCliente = cliente?.Id,
                    IdListaPrecio = lista,
                    Descuento = descuento,
                    Cobro = new CobroDTO
                    {
                        TipoComprobante = Azar.Next(100) < 80 ? E_TipoComprobante.Tique : E_TipoComprobante.TiqueNoFiscal,
                        FormaPago = forma, MontoRecibido = recibido, Vuelto = recibido - total
                    }
                });
                Ok(res, "venta " + n);
                foreach (var it in items) Stock[it.IdArticulo] -= it.Cantidad;
                confirmadas++;

                if (_anular.Contains(n))
                {
                    var idVenta = VentasBLL.Current.ObtenerLista(new ReqVentasObtener(vendedor)).Ventas
                        .First(v => v.NroVenta == res.NroVenta).IdVenta;
                    Ok(VentasBLL.Current.Anular(new ReqVentaAnular(vendedor) { Id = idVenta }), "anular venta " + res.NroVenta);
                    foreach (var it in items) Stock[it.IdArticulo] += it.Cantidad;
                    anuladas++;
                }
            }
            Console.WriteLine($"Ventas {desde} a {hasta}: {confirmadas} confirmadas, {anuladas} anuladas.");
        }

        private static List<VentaItemDTO> ArmarCarrito(Guid lista, bool mayorista)
        {
            var items = new List<VentaItemDTO>();
            int lineas = mayorista ? Azar.Next(3, 7) : Elegir(new[] { 1, 2, 3, 4 }, x => x == 1 ? 35 : x == 2 ? 35 : x == 3 ? 20 : 10);
            for (int i = 0; i < lineas; i++)
            {
                var disponibles = Articulos.Where(a => Stock[a.Id] > 0 && items.All(x => x.IdArticulo != a.Id)).ToList();
                if (disponibles.Count == 0) break;
                var art = Elegir(disponibles, a => a.Popularidad);
                decimal cantidad = mayorista ? Azar.Next(3, 13) : (Azar.Next(100) < 75 ? 1 : Azar.Next(2, 4));
                cantidad = Math.Min(cantidad, Stock[art.Id]);   // no vender más de lo que hay
                if (cantidad <= 0) continue;
                items.Add(new VentaItemDTO
                {
                    IdArticulo = art.Id, Codigo = art.Codigo, Descripcion = art.Descripcion,
                    Cantidad = cantidad, PrecioUnitario = Precios[lista][art.Id]
                });
            }
            return items;
        }

        private static T Elegir<T>(IList<T> opciones, Func<T, int> peso)
        {
            int total = opciones.Sum(peso);
            int r = Azar.Next(total);
            foreach (var o in opciones)
            {
                r -= peso(o);
                if (r < 0) return o;
            }
            return opciones[opciones.Count - 1];
        }
        #endregion

        #region "BAJAS"
        /// <summary>Registros dados de baja, para que las grillas muestren el filtro de Estado.</summary>
        private static void BajasFinales()
        {
            // Artículo discontinuado (sin stock ni ventas).
            var idTarjeta = InsertarArticulo("LIB006", "Tarjeta telefónica prepaga", "Librería");
            Ok(ArticulosBLL.Current.Eliminar(new ReqArticuloEliminar(_sofia) { Id = idTarjeta }), "baja de artículo");

            var sosa = Clientes.First(c => c.Nombre == "Federico Sosa");
            Ok(ClientesBLL.Current.Eliminar(new ReqClienteEliminar(_lucia) { Id = sosa.Id }), "baja de cliente");

            Console.WriteLine("Bajas: 1 artículo discontinuado y 1 cliente.");
        }
        #endregion

        #region "VERIFICACIÓN"
        private static void Verificar()
        {
            var articulos = ArticulosBLL.Current.ObtenerLista(new ReqArticulosObtener(_admin)).Articulos;
            int distintos = 0;
            foreach (var a in Articulos)
            {
                var enBase = articulos.First(x => x.IdArticulo == a.Id).StockActual;
                if (enBase != Stock[a.Id])
                {
                    distintos++;
                    Console.WriteLine($"  Stock distinto en {a.Codigo}: base {enBase}, esperado {Stock[a.Id]}");
                }
            }
            if (distintos > 0) throw new Exception($"{distintos} artículo(s) con stock distinto al esperado.");
            if (Stock.Values.Any(s => s < 0)) throw new Exception("Hay stock negativo.");
            Console.WriteLine("Verificación: el stock de los 30 artículos coincide con lo esperado y ninguno es negativo.");
        }
        #endregion

        #region "AUXILIARES"
        private static void Ok(ResBase res, string que)
        {
            if (res == null || !res.Success)
                throw new Exception($"Falló {que}: {res?.Message}");
        }
        #endregion
    }
}
