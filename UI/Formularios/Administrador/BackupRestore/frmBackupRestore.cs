using DevExpress.XtraEditors;
using Services.Domain.BLL;
using Services.Domain.Enums;
using Services.BLL.Services;
using Services.Facade.Extensions;
using Services.Facade.Observer;
using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using UI.Helpers;

namespace UI.Formularios.Administrador.BackupRestore
{
    public partial class frmBackupRestore : XtraForm, IObserver
    {
        #region "PROPIEDADES"
        public Services.Domain.GlobalCliente Sesion { get; private set; }
        #endregion

        #region "CONSTRUCTOR"
        public frmBackupRestore(Services.Domain.GlobalCliente sesion)
        {
            this.Sesion = sesion;
            InitializeComponent();
            FormSubject.Current.Attach(this);
            ConfigurarTextos();
        }
        #endregion

        #region "METODOS"
        private void ConfigurarTextos()
        {
            this.Text = "Copias de Seguridad".Translate();
            btnBackup.Text = "Generar Backup".Translate();
            btnRestore.Text = "Restaurar Backup".Translate();
            lblInstrucciones.Text = "Seleccione una opción para gestionar la copia de seguridad de la base de datos.".Translate();
        }

        private void MostrarResultado(Services.Domain.BLL.Base.ResBase res)
        {
            if (res.Success)
            {
                XtraMessageBox.Show(res.Message.Translate(), "Éxito".Translate(), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                XtraMessageBox.Show(res.Message.Translate(), "Error".Translate(), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region "EVENTOS"
        private void btnBackup_Click(object sender, EventArgs e)
        {
            string defaultPath = Services.Domain.ApplicationSettings.Current.DefaultBackupPath;

            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Seleccioná la carpeta donde guardar los backups";
                folderDialog.ShowNewFolderButton = true;

                // Abrir el diálogo ya parado en la carpeta por defecto
                if (!string.IsNullOrWhiteSpace(defaultPath) && System.IO.Directory.Exists(defaultPath))
                    folderDialog.SelectedPath = defaultPath;

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    Cursor.Current = Cursors.WaitCursor;
                    var req = new ReqBackupRealizar(this.Sesion) { RutaArchivo = folderDialog.SelectedPath };
                    var res = BackupBLL.Current.RealizarBackup(req, this.Sesion);
                    Cursor.Current = Cursors.Default;

                    MostrarResultado(res);
                }
            }
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            // Se elige la CARPETA de la tanda de backup, no un archivo suelto: el sistema
            // trabaja con dos bases de datos y hay que restaurarlas juntas.
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Seleccioná la carpeta del backup que querés restaurar".Translate();
                folderDialog.ShowNewFolderButton = false;

                string defaultPath = Services.Domain.ApplicationSettings.Current.DefaultBackupPath;
                if (!string.IsNullOrWhiteSpace(defaultPath) && System.IO.Directory.Exists(defaultPath))
                    folderDialog.SelectedPath = defaultPath;

                if (folderDialog.ShowDialog() != DialogResult.OK) return;

                // Primero se averigua qué hay en la carpeta, sin tocar nada, para poder
                // confirmar con el usuario qué bases y de qué fecha se van a sobrescribir.
                var resInspeccion = BackupBLL.Current.InspeccionarCarpeta(
                    new ReqBackupInspeccionar(this.Sesion) { RutaCarpeta = folderDialog.SelectedPath },
                    this.Sesion);

                if (!resInspeccion.Success)
                {
                    MostrarResultado(resInspeccion);
                    return;
                }

                if (!ConfirmarRestauracion(resInspeccion)) return;

                Cursor.Current = Cursors.WaitCursor;
                var res = BackupBLL.Current.RealizarRestore(
                    new ReqBackupRestaurar(this.Sesion) { RutaCarpeta = folderDialog.SelectedPath },
                    this.Sesion);
                Cursor.Current = Cursors.Default;

                MostrarResultado(res);

                // Alcanza con que se haya tocado UNA base para que los datos cargados en
                // memoria dejen de valer, aunque el resultado global haya sido un error.
                if (res.BasesRestauradas.Count > 0)
                {
                    Application.Restart();
                }
            }
        }

        private bool ConfirmarRestauracion(ResBackupInspeccionar inspeccion)
        {
            StringBuilder detalle = new StringBuilder();

            detalle.AppendLine("Se van a sobrescribir estas bases de datos:".Translate());
            detalle.AppendLine();

            foreach (var backup in inspeccion.Backups)
            {
                detalle.AppendLine($"     {backup.NombreBase}   -   {backup.FechaBackup:dd/MM/yyyy HH:mm}");
            }

            if (inspeccion.Ignorados.Count > 0)
            {
                detalle.AppendLine();
                detalle.AppendLine("Se ignoran estos archivos porque no corresponden a ninguna base configurada:".Translate());

                foreach (string ignorado in inspeccion.Ignorados)
                {
                    detalle.AppendLine($"     {ignorado}");
                }
            }

            detalle.AppendLine();
            detalle.AppendLine("Se pierden todos los datos actuales y se va a cerrar la sesión.".Translate());
            detalle.AppendLine("¿Desea continuar?".Translate());

            return XtraMessageBox.Show(
                detalle.ToString(),
                "Confirmar restauración".Translate(),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) == DialogResult.Yes;
        }
        #endregion

        #region "OBSERVER"
        public void Update<T>(T value, object data = null)
        {
            if (E_FormsServicesValues.Idioma.Equals(value))
            {
                ConfigurarTextos();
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
