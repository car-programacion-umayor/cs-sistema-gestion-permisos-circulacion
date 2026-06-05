using System;
using System.Windows.Forms;

namespace SistemaPermisosCirculacion.Vistas
{
    /// <summary>
    /// Formulario contenedor principal encargado de la gestión de módulos y navegación.
    /// </summary>
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
            // Carga predeterminada del módulo de contribuyentes al inicio del sistema
            itemContribuyentes_Click(null, null);
        }

        private void itemCerrarSesion_Click(object sender, EventArgs e)
        {
            // Verificación de intención para el cierre de la sesión actual
            DialogResult confirmacion = MessageBox.Show("¿Está seguro que desea finalizar la sesión?",
                                                       "Cerrar Sesión", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                Form login = Application.OpenForms["FrmLogin"];

                if (login != null)
                {
                    login.Show();
                    this.Close();
                }
                else
                {
                    Application.Exit();
                }
            }
        }

        /// <summary>
        /// Realiza la transición dinámica de controles de usuario en el panel principal.
        /// </summary>
        /// <param name="modulo">Control de usuario a instanciar.</param>
        private void AbrirModulo(UserControl modulo)
        {
            // Liberación de memoria de instancias anteriores para optimizar el rendimiento
            foreach (System.Windows.Forms.Control control in pnlPrincipal.Controls)
            {
                control.Dispose();
            }

            pnlPrincipal.Controls.Clear();
            modulo.Dock = DockStyle.Fill;
            pnlPrincipal.Controls.Add(modulo);
        }

        // --- Manejadores de Eventos para la Navegación de Módulos ---

        private void itemVehiculos_Click(object sender, EventArgs e)
        {
            AbrirModulo(new UC_Vehiculos());
        }

        private void itemContribuyentes_Click(object sender, EventArgs e)
        {
            AbrirModulo(new UC_Contribuyentes());
        }

        private void itemListado_Click(object sender, EventArgs e)
        {
            AbrirModulo(new UC_ListadoGeneral());
        }

        private void itemBusqueda_Click(object sender, EventArgs e)
        {
            AbrirModulo(new UC_Consultas());
        }

        /// <summary>
        /// Gestiona la terminación de procesos al cerrar la ventana principal.
        /// </summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.CloseReason == CloseReason.UserClosing)
            {
                Form login = Application.OpenForms["FrmLogin"];
                if (login == null || !login.Visible)
                {
                    Application.Exit();
                }
            }
        }
    }
}