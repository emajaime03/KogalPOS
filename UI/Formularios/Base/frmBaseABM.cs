using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using Services.Domain;
using Services.Domain.BLL.Base;
using Services.Domain.Enums;
using Services.Facade.Extensions;
using Services.Facade.Observer;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using UI.Helpers;

namespace UI.Formularios.Base
{
    /// <summary>
    /// Formulario base para pantallas ABM (Alta/Baja/Modificación).
    /// Proporciona funcionalidad común: botones de acción, manejo de estados y estilos.
    /// Los formularios derivados deben agregar sus propios controles de datos.
    /// </summary>
    public partial class frmBaseABM : IObserver
    {
        #region "PROPIEDADES"

        /// <summary>
        /// Botones agregados por las pantallas derivadas. Se guardan para retraducirlos
        /// cuando cambia el idioma (la clave está en el Tag de cada uno).
        /// </summary>
        private readonly List<SimpleButton> _botonesPersonalizados = new List<SimpleButton>();

        /// <summary>
        /// Orden actual de la botonera inferior. Arranca con los dos botones del diseñador.
        /// </summary>
        private readonly List<SimpleButton> _botonesInferiores;

        /// <summary>
        /// Sesión del usuario actual del sistema.
        /// </summary>
        public GlobalCliente Sesion { get; private set; }

        /// <summary>
        /// Indica si el botón Nuevo está visible
        /// </summary>
        public bool MostrarBotonModificar
        {
            get => btnModificar.Visible;
            set => btnModificar.Visible = value;
        }

        /// <summary>
        /// Indica si el botón Eliminar está visible
        /// </summary>
        public bool MostrarBotonEliminar
        {
            get => btnEliminar.Visible;
            set => btnEliminar.Visible = value;
        }

        /// <summary>
        /// Indica si el botón Restaurar está visible
        /// </summary>
        public bool MostrarBotonRestaurar
        {
            get => btnRestaurar.Visible;
            set => btnRestaurar.Visible = value;
        }

        /// <summary>
        /// Identificador del registro actual (Guid.Empty para nuevo)
        /// </summary>
        protected Guid Id { get; set; }

        /// <summary>
        /// Tipo de pantalla actual (Visualizar, Modificar, Nuevo, etc.)
        /// </summary>
        private E_TipoPantalla _tipoPantalla;
        protected E_TipoPantalla TipoPantalla
        {
            get => _tipoPantalla;
            set
            {
                _tipoPantalla = value;
                ActualizarEstadoBotones(value);
                OnTipoPantallaCambiado(value);
            }
        }

        /// <summary>
        /// Indica si la pantalla está en modo edición (Modificar o Nuevo)
        /// </summary>
        protected bool EsModoEdicion => TipoPantalla == E_TipoPantalla.Modificar || TipoPantalla == E_TipoPantalla.Nuevo;

        /// <summary>
        /// Indica si es un registro nuevo
        /// </summary>
        protected bool EsNuevo => Id == Guid.Empty;

        #endregion

        #region "CONSTRUCTOR"

        public frmBaseABM()
        {
            InitializeComponent();
            _botonesInferiores = new List<SimpleButton> { btnAceptar, btnCancelar };
            ConfigurarEventosBase();
            FormSubject.Current.Attach(this);
        }

        public frmBaseABM(GlobalCliente sesion) : this()
        {
            Sesion = sesion;
        }

        public frmBaseABM(GlobalCliente sesion, Guid id) : this(sesion)
        {
            Id = id;
        }

        #endregion

        #region "METODOS VIRTUALES - PARA SOBRESCRIBIR"

        /// <summary>
        /// Configura los textos de la pantalla (tÃ­tulos, labels, etc.)
        /// Sobrescribir en clases derivadas.
        /// </summary>
        protected virtual void ConfigurarTextos()
        {
            // Textos base de los botones
            btnModificar.Text = "Modificar".Translate();
            btnEliminar.Text = "Eliminar".Translate();
            btnRestaurar.Text = "Restaurar".Translate();
            btnAceptar.Text = "Aceptar".Translate();
            btnCancelar.Text = "Cancelar".Translate();

            // Botones que agregó la pantalla derivada: la clave quedó guardada en el Tag.
            foreach (var boton in _botonesPersonalizados)
            {
                boton.Text = ((string)boton.Tag).Translate();
            }
        }

        /// <summary>
        /// Configura las grillas y columnas del formulario.
        /// Sobrescribir en clases derivadas.
        /// </summary>
        protected virtual void ConfigurarGrillas()
        {
            // Implementar en clases derivadas
        }

        /// <summary>
        /// Carga los datos de la pantalla desde el servicio.
        /// Sobrescribir en clases derivadas.
        /// </summary>
        protected virtual void CargarDatos()
        {
            // Implementar en clases derivadas
        }

        /// <summary>
        /// Valida los datos antes de guardar.
        /// Sobrescribir en clases derivadas.
        /// </summary>
        /// <returns>True si la Validación es exitosa</returns>
        protected virtual bool ValidarDatos()
        {
            return true;
        }

        /// <summary>
        /// Guarda los datos (insertar o modificar).
        /// Sobrescribir en clases derivadas.
        /// </summary>
        /// <returns>True si se guardó correctamente</returns>
        protected virtual bool GuardarDatos()
        {
            return true;
        }

        /// <summary>
        /// Elimina el registro actual (eliminación Lógica).
        /// Sobrescribir en clases derivadas.
        /// </summary>
        /// <returns>True si se eliminó correctamente</returns>
        protected virtual bool EliminarRegistro()
        {
            return true;
        }

        /// <summary>
        /// Restaura el registro eliminado.
        /// Sobrescribir en clases derivadas.
        /// </summary>
        /// <returns>True si se restauró correctamente</returns>
        protected virtual bool RestaurarRegistro()
        {
            return true;
        }

        /// <summary>
        /// Se ejecuta cuando cambia el tipo de pantalla.
        /// Sobrescribir para aplicar estilos o Lógica adicional.
        /// </summary>
        protected virtual void OnTipoPantallaCambiado(E_TipoPantalla tipoPantalla)
        {
            // Implementar en clases derivadas si se necesita
        }

        /// <summary>
        /// Obtiene el valor del enum E_FormsServicesValues que corresponde a esta entidad.
        /// Sobrescribir en clases derivadas para notificar cambios.
        /// </summary>
        protected virtual E_FormsServicesValues? GetFormServiceValue()
        {
            return null;
        }

        #endregion

        #region "METODOS PROTEGIDOS - HELPERS"

        /// <summary>
        /// Inicializa el formulario. Llamar desde el constructor de la clase derivada.
        /// </summary>
        protected void InicializarFormulario()
        {
            ConfigurarEstiloBotones();
            ConfigurarTextos();
            ConfigurarGrillas();
            CargarDatos();
        }

        /// <summary>
        /// Aplica estilo de visualizaciÃ³n a una grilla (solo lectura)
        /// </summary>
        protected void AplicarEstiloGrillaVisualizacion(GridView gridView)
        {
            ControlFactory.AplicarModoGrillaVisualizacion(gridView);
        }

        /// <summary>
        /// Aplica estilo de edición a una grilla
        /// </summary>
        protected void AplicarEstiloGrillaEdicion(GridView gridView)
        {
            ControlFactory.AplicarModoGrillaEdicion(gridView);
        }

        /// <summary>
        /// Aplica estilo a un TextEdit segÃºn el modo (edición o visualizaciÃ³n)
        /// </summary>
        protected void AplicarEstiloTextEdit(TextEdit textEdit, bool esEditable)
        {
            if (esEditable)
                ControlFactory.AplicarModoEdicion(textEdit);
            else
                ControlFactory.AplicarModoVisualizacion(textEdit);
        }

        /// <summary>
        /// Aplica estilo a un LayoutControlItem (que contiene el label) segÃºn el modo
        /// </summary>
        protected void AplicarEstiloLayoutItem(DevExpress.XtraLayout.LayoutControlItem item, bool esEditable)
        {
            if (esEditable)
                ControlFactory.AplicarModoEdicionItems(item);
            else
                ControlFactory.AplicarModoVisualizacionItems(item);
        }

        /// <summary>
        /// Flujo estándar de guardado: valida, guarda, notifica y cierra (alta) o recarga
        /// (modificación). Es el que ejecuta el botón Aceptar, y lo reutilizan las pantallas
        /// que ofrecen variantes propias del guardado (por ejemplo "Aceptar y Enviar").
        /// </summary>
        /// <param name="accionPostGuardado">
        /// Se ejecuta con el registro ya persistido, antes de cerrar o recargar.
        /// </param>
        /// <returns>True si se guardó correctamente</returns>
        protected bool EjecutarGuardado(Action accionPostGuardado = null)
        {
            if (!ValidarDatos()) return false;

            if (!GuardarDatos()) return false;

            // Se captura antes de la acción extra: si ésta recarga la pantalla, TipoPantalla cambia.
            bool eraNuevo = TipoPantalla == E_TipoPantalla.Nuevo;

            XtraMessageBox.Show(
                eraNuevo
                    ? "Registro creado exitosamente".Translate()
                    : "Registro modificado exitosamente".Translate(),
                "Éxito".Translate(),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            if (accionPostGuardado != null)
            {
                accionPostGuardado();
            }

            NotificarCambio();

            if (eraNuevo)
            {
                this.Close();
            }
            else
            {
                CargarDatos();
            }

            return true;
        }

        /// <summary>
        /// Notifica a los observadores que hubo un cambio
        /// </summary>
        protected void NotificarCambio()
        {
            var formServiceValue = GetFormServiceValue();
            if (formServiceValue.HasValue)
            {
                FormSubject.Current.Notify(formServiceValue.Value);
            }
        }

        /// <summary>
        /// Si la BLL rechazó la operación (validación de negocio o error), muestra su mensaje.
        /// Devuelve el resultado para usarlo directamente en GuardarDatos, EliminarRegistro o RestaurarRegistro.
        /// </summary>
        protected bool InformarResultado(ResBase res)
        {
            if (!res.Success)
            {
                XtraMessageBox.Show(
                    res.Message.Translate(),
                    "Validación".Translate(),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            return res.Success;
        }

        #endregion

        #region "BOTONES PERSONALIZADOS"

        /// <summary>
        /// Crea un botón con el estilo de la botonera superior (la de Modificar / Eliminar /
        /// Restaurar) y lo inserta en la posición indicada.
        /// </summary>
        /// <param name="texto">Texto en español; se retraduce solo al cambiar el idioma.</param>
        /// <param name="onClick">Handler del click.</param>
        /// <param name="posicion">índice donde insertarlo; -1 (default) lo agrega al final.</param>
        /// <returns>El botón creado, para que la pantalla controle su Enabled.</returns>
        protected SimpleButton AgregarBotonSuperior(string texto, EventHandler onClick, int posicion = -1)
        {
            var boton = CrearBotonPersonalizado(texto, onClick);
            // Se copia el tamaño de un botón del Designer: esos ya pasaron por el AutoScale del form
            // (escala de Windows al 125%, 150%, etc.). Un tamaño fijo acá quedaría sin escalar,
            // porque el botón se agrega después de InitializeComponent.
            boton.Size = btnModificar.Size;
            boton.Margin = btnModificar.Margin;
            ButtonStyleHelper.AplicarEstiloOutlineSecundario(boton);

            flpBotoneraSuperior.Controls.Add(boton);

            if (posicion >= 0 && posicion < flpBotoneraSuperior.Controls.Count)
            {
                flpBotoneraSuperior.Controls.SetChildIndex(boton, posicion);
            }

            return boton;
        }

        /// <summary>
        /// Crea un botón con el estilo de la botonera inferior (la de Aceptar / Cancelar) y lo
        /// inserta en la posición indicada, redistribuyendo el ancho entre todas las columnas.
        /// </summary>
        /// <param name="texto">Texto en español; se retraduce solo al cambiar el idioma.</param>
        /// <param name="onClick">Handler del click.</param>
        /// <param name="posicion">índice donde insertarlo; -1 (default) lo agrega al final.</param>
        /// <returns>El botón creado, para que la pantalla controle su Enabled.</returns>
        protected SimpleButton AgregarBotonInferior(string texto, EventHandler onClick, int posicion = -1)
        {
            var boton = CrearBotonPersonalizado(texto, onClick);
            boton.Dock = DockStyle.Fill;
            ButtonStyleHelper.AplicarEstiloPrimario(boton);

            if (posicion >= 0 && posicion < _botonesInferiores.Count)
            {
                _botonesInferiores.Insert(posicion, boton);
            }
            else
            {
                _botonesInferiores.Add(boton);
            }

            ReconstruirBotoneraInferior();

            return boton;
        }

        /// <summary>
        /// Crea el botón y lo registra para que ConfigurarTextos lo retraduzca.
        /// La clave de traducción (el texto en español) queda guardada en el Tag.
        /// </summary>
        private SimpleButton CrearBotonPersonalizado(string texto, EventHandler onClick)
        {
            var boton = new SimpleButton
            {
                Name = "btn" + texto.Replace(" ", string.Empty),
                Tag = texto,
                Text = texto.Translate()
            };

            if (onClick != null)
            {
                boton.Click += onClick;
            }

            _botonesPersonalizados.Add(boton);

            return boton;
        }

        /// <summary>
        /// Reparte el ancho de la botonera inferior en partes iguales y reubica los botones
        /// en el orden de _botonesInferiores.
        /// </summary>
        private void ReconstruirBotoneraInferior()
        {
            tlpBotones.SuspendLayout();

            tlpBotones.Controls.Clear();
            tlpBotones.ColumnStyles.Clear();
            tlpBotones.ColumnCount = _botonesInferiores.Count;

            for (int i = 0; i < _botonesInferiores.Count; i++)
            {
                tlpBotones.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 100f / _botonesInferiores.Count));

                // Sin margen contra los bordes del panel; 5px de separación entre botones.
                var boton = _botonesInferiores[i];
                boton.Margin = new Padding(
                    i == 0 ? 0 : 5,
                    0,
                    i == _botonesInferiores.Count - 1 ? 0 : 5,
                    0);

                tlpBotones.Controls.Add(boton, i, 0);
            }

            tlpBotones.ResumeLayout(true);
        }

        #endregion

        #region "METODOS PRIVADOS"

        private void ConfigurarEventosBase()
        {
            btnModificar.Click += BtnModificar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnRestaurar.Click += BtnRestaurar_Click;
            btnAceptar.Click += BtnAceptar_Click;
            btnCancelar.Click += BtnCancelar_Click;
        }

        private void ConfigurarEstiloBotones()
        {
            ButtonStyleHelper.ConfigurarBotonesABM(
                btnModificar: btnModificar,
                btnEliminar: btnEliminar,
                btnRestaurar: btnRestaurar,
                btnAceptar: btnAceptar,
                btnCancelar: btnCancelar
            );
        }

        private void ActualizarEstadoBotones(E_TipoPantalla tipoPantalla)
        {
            switch (tipoPantalla)
            {
                case E_TipoPantalla.Visualizar:
                    btnModificar.Enabled = true;
                    btnEliminar.Enabled = true;
                    btnRestaurar.Enabled = false;
                    btnAceptar.Enabled = false;
                    btnCancelar.Enabled = false;
                    break;

                case E_TipoPantalla.VisualizarEliminado:
                    btnModificar.Enabled = false;
                    btnEliminar.Enabled = false;
                    btnRestaurar.Enabled = true;
                    btnAceptar.Enabled = false;
                    btnCancelar.Enabled = false;
                    break;

                case E_TipoPantalla.Modificar:
                case E_TipoPantalla.Nuevo:
                    btnModificar.Enabled = false;
                    btnEliminar.Enabled = false;
                    btnRestaurar.Enabled = false;
                    btnAceptar.Enabled = true;
                    btnCancelar.Enabled = true;
                    break;
            }
        }

        #endregion

        #region "EVENTOS DE BOTONES"

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            TipoPantalla = E_TipoPantalla.Modificar;
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            var result = XtraMessageBox.Show(
                "¿Está seguro que desea eliminar este registro?".Translate(),
                "Confirmar eliminación".Translate(),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            if (EliminarRegistro())
            {
                XtraMessageBox.Show(
                    "Registro eliminado exitosamente".Translate(),
                    "Éxito".Translate(),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                NotificarCambio();
                TipoPantalla = E_TipoPantalla.VisualizarEliminado;
            }
        }

        private void BtnRestaurar_Click(object sender, EventArgs e)
        {
            var result = XtraMessageBox.Show(
                "¿Está seguro que desea restaurar este registro?".Translate(),
                "Confirmar restauración".Translate(),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            if (RestaurarRegistro())
            {
                XtraMessageBox.Show(
                    "Registro restaurado exitosamente".Translate(),
                    "Éxito".Translate(),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                NotificarCambio();
                TipoPantalla = E_TipoPantalla.Visualizar;
            }
        }

        private void BtnAceptar_Click(object sender, EventArgs e)
        {
            EjecutarGuardado();
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            if (TipoPantalla == E_TipoPantalla.Nuevo)
            {
                this.Close();
            }
            else
            {
                CargarDatos();
            }
        }

        #endregion

        #region "IMPLEMENTACION IOBSERVER"

        public virtual void Update<T>(T value, object data = null)
        {
            if (E_FormsServicesValues.Idioma.Equals(value))
            {
                ConfigurarTextos();
            }

            var formValue = GetFormServiceValue();
            if (formValue.HasValue && formValue.Value.Equals(value))
            {
                CargarDatos();
            }
        }

        #endregion

        #region "DISPOSE"

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            FormSubject.Current.Detach(this);
            base.OnFormClosed(e);
        }

        #endregion
    }
}
