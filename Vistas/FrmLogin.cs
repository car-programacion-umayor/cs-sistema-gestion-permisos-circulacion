using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SistemaPermisosCirculacion.Datos;
using SistemaPermisosCirculacion.Control;

namespace SistemaPermisosCirculacion.Vistas
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
            txtClave.UseSystemPasswordChar = true;

            // Define el botón de entrada por defecto al presionar la tecla Enter
            this.AcceptButton = btnLogin;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Limpieza de espacios en blanco en la entrada de usuario
            string usuarioInput = txtUsuario.Text.Trim();
            string claveInput = txtClave.Text;

            if (string.IsNullOrEmpty(usuarioInput) || string.IsNullOrEmpty(claveInput))
            {
                MessageBox.Show("Por favor, ingrese sus credenciales para acceder al sistema.",
                                "Campos Incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var con = Datos.Conexion.AbrirConexion())
                {
                    if (con != null)
                    {
                        // Obtención del hash SHA256 de la contraseña ingresada
                        string claveCifrada = Control.Encrypt.GetSHA256(claveInput);

                        // Validación de credenciales en la base de datos
                        string query = "SELECT id FROM usuario WHERE user = @user AND password = @pass";
                        MySqlCommand cmd = new MySqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@user", usuarioInput);
                        cmd.Parameters.AddWithValue("@pass", claveCifrada);

                        var resultado = cmd.ExecuteScalar();

                        if (resultado != null)
                        {
                            MessageBox.Show($"Bienvenido(a) al sistema, {usuarioInput}.",
                                            "Acceso Concedido", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            FrmPrincipal principal = new FrmPrincipal();

                            // Al cerrar el formulario principal, se regresa al login
                            principal.FormClosed += (s, args) => {
                                this.LimpiarCampos();
                                this.Show();
                            };

                            principal.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Las credenciales ingresadas no coinciden con nuestros registros.",
                                            "Error de Autenticación", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            txtClave.Clear();
                            txtClave.Focus();
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error de comunicación con el servidor: " + ex.Message, "Inconsistencia de Evidencia");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de sistema: " + ex.Message, "Inconsistencia de Evidencia");
            }
        }

        private void chkVerClave_CheckedChanged(object sender, EventArgs e)
        {
            // Alterna la visibilidad de los caracteres de la contraseña
            txtClave.UseSystemPasswordChar = !chkVerClave.Checked;
        }

        public void LimpiarCampos()
        {
            txtUsuario.Clear();
            txtClave.Clear();
            chkVerClave.Checked = false;
            txtUsuario.Focus();
        }

        private void FrmLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Finaliza la ejecución de la aplicación al cerrar la ventana
            Application.Exit();
        }
    }
}