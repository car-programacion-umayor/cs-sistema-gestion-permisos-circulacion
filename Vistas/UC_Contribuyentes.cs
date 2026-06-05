using SistemaPermisosCirculacion.Datos;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Common;
using System;
using System.Data;
using System.Windows.Forms;

namespace SistemaPermisosCirculacion.Vistas
{
    /// <summary>
    /// Módulo para la gestión y administración de datos de contribuyentes.
    /// </summary>
    public partial class UC_Contribuyentes : UserControl
    {
        private int idContribuyenteSeleccionado = 0;

        public UC_Contribuyentes()
        {
            InitializeComponent();

            cmbComunas.DropDownStyle = ComboBoxStyle.DropDown;
            CargarComboComunas();
            CargarComboBusqueda();
            LimpiarCampos();
        }

        private void CargarComboComunas()
        {
            try
            {
                using (MySqlConnection conexion = Conexion.AbrirConexion())
                {
                    if (conexion != null)
                    {
                        string sql = "SELECT id, nombre FROM comuna ORDER BY nombre ASC";
                        MySqlDataAdapter adaptador = new MySqlDataAdapter(sql, conexion);
                        DataTable dt = new DataTable();
                        adaptador.Fill(dt);

                        cmbComunas.DataSource = null;
                        cmbComunas.ValueMember = "id";
                        cmbComunas.DisplayMember = "nombre";
                        cmbComunas.DataSource = dt;
                        cmbComunas.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fallo al cargar catálogo de comunas: " + ex.Message, "Inconsistencia de Datos");
            }
        }

        private void CargarComboBusqueda()
        {
            try
            {
                using (MySqlConnection conexion = Conexion.AbrirConexion())
                {
                    if (conexion != null)
                    {
                        string sql = "SELECT id, rut FROM contribuyente";
                        MySqlDataAdapter adaptador = new MySqlDataAdapter(sql, conexion);
                        DataTable dt = new DataTable();
                        adaptador.Fill(dt);

                        // Desvinculación de evento para evitar ejecuciones automáticas durante la carga
                        cmbBuscarContribuyente.SelectedIndexChanged -= cmbBuscarContribuyente_SelectedIndexChanged;
                        cmbBuscarContribuyente.DataSource = null;
                        cmbBuscarContribuyente.ValueMember = "id";
                        cmbBuscarContribuyente.DisplayMember = "rut";
                        cmbBuscarContribuyente.DataSource = dt;
                        cmbBuscarContribuyente.SelectedIndex = -1;
                        cmbBuscarContribuyente.SelectedIndexChanged += cmbBuscarContribuyente_SelectedIndexChanged;
                    }
                }
            }
            catch (Exception) { }
        }
        private bool ValidarRutPrueba(string rut)
        {
            rut = rut.Trim().ToUpper();

            // Quitar puntos por si alguien escribe 27.172.567-1
            rut = rut.Replace(".", "");

            // Acepta formato con guion: 7 u 8 números + guion + número o K
            if (System.Text.RegularExpressions.Regex.IsMatch(rut, @"^\d{7,8}-[\dK]$"))
            {
                return true;
            }

            // Acepta formato sin guion: 8 o 9 caracteres, números y posible K final
            if (System.Text.RegularExpressions.Regex.IsMatch(rut, @"^\d{7,8}[\dK]$"))
            {
                return true;
            }

            return false;
        }
        private string FormatearRutPrueba(string rut)
        {
            rut = rut.Trim().ToUpper();
            rut = rut.Replace(".", "").Replace("-", "");

            if (rut.Length < 2)
            {
                return rut;
            }

            string cuerpo = rut.Substring(0, rut.Length - 1);
            string dv = rut.Substring(rut.Length - 1, 1);

            return cuerpo + "-" + dv;
        }
        private int ObtenerORegistrarComuna(MySqlConnection conexion, string nombreComuna)
        {
            nombreComuna = nombreComuna.Trim();

            if (string.IsNullOrWhiteSpace(nombreComuna))
            {
                throw new Exception("Debe ingresar o seleccionar una comuna.");
            }

            // Buscar si la comuna ya existe
            string sqlBuscar = "SELECT id FROM comuna WHERE LOWER(nombre) = LOWER(@nombre) LIMIT 1";

            using (MySqlCommand cmdBuscar = new MySqlCommand(sqlBuscar, conexion))
            {
                cmdBuscar.Parameters.AddWithValue("@nombre", nombreComuna);

                object resultado = cmdBuscar.ExecuteScalar();

                if (resultado != null)
                {
                    return Convert.ToInt32(resultado);
                }
            }

            // Si no existe, registrar nueva comuna
            string sqlInsertar = "INSERT INTO comuna (nombre) VALUES (@nombre); SELECT LAST_INSERT_ID();";

            using (MySqlCommand cmdInsertar = new MySqlCommand(sqlInsertar, conexion))
            {
                cmdInsertar.Parameters.AddWithValue("@nombre", nombreComuna);

                int nuevoId = Convert.ToInt32(cmdInsertar.ExecuteScalar());

                return nuevoId;
            }
        }
        private void btnGuardarContribuyente_Click(object sender, EventArgs e)
        {
            txtRut.Text = FormatearRutPrueba(txtRut.Text);

            if (!ValidarRutPrueba(txtRut.Text))
            {
                MessageBox.Show("El RUT ingresado no tiene un formato válido. Ejemplo correcto: 27172567-1",
                                "RUT inválido",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                txtRut.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRut.Text) || string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) || string.IsNullOrWhiteSpace(cmbComunas.Text))
            {
                MessageBox.Show("Debe completar los campos obligatorios para guardar el registro.",
                                "Información Incompleta",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conexion = Conexion.AbrirConexion())
                {
                    if (conexion == null) return;

                    int idComuna = ObtenerORegistrarComuna(conexion, cmbComunas.Text);

                    Modelos.Contribuyente contribuyente = new Modelos.Contribuyente
                    {
                        Rut = txtRut.Text.Trim().ToUpper(),
                        Nombre = txtNombre.Text.Trim(),
                        Apellido = txtApellido.Text.Trim(),
                        Nacionalidad = txtNacionalidad.Text.Trim(),
                        Direccion = txtDireccion.Text.Trim(),
                        IdComuna = idComuna
                    };

                    using (MySqlCommand comando = new MySqlCommand())
                    {
                        comando.Connection = conexion;

                        if (idContribuyenteSeleccionado > 0)
                        {
                            comando.CommandText = @"UPDATE contribuyente 
                                            SET nombre=@nom, 
                                                apellido=@ape, 
                                                nacionalidad=@nac, 
                                                direccion=@dir, 
                                                id_comuna=@idC 
                                            WHERE id=@id";

                            comando.Parameters.AddWithValue("@id", idContribuyenteSeleccionado);
                        }
                        else
                        {
                            string sqlExiste = "SELECT COUNT(*) FROM contribuyente WHERE rut = @rut";

                            using (MySqlCommand cmdExiste = new MySqlCommand(sqlExiste, conexion))
                            {
                                cmdExiste.Parameters.AddWithValue("@rut", contribuyente.Rut);

                                int existe = Convert.ToInt32(cmdExiste.ExecuteScalar());

                                if (existe > 0)
                                {
                                    MessageBox.Show("Ya existe un contribuyente registrado con ese RUT. Use el botón Buscar para cargar sus datos.",
                                                    "RUT duplicado",
                                                    MessageBoxButtons.OK,
                                                    MessageBoxIcon.Warning);
                                    return;
                                }
                            }

                            comando.CommandText = @"INSERT INTO contribuyente 
                                            (rut, nombre, apellido, nacionalidad, direccion, id_comuna) 
                                            VALUES 
                                            (@rut, @nom, @ape, @nac, @dir, @idC)";

                            comando.Parameters.AddWithValue("@rut", contribuyente.Rut);
                        }

                        comando.Parameters.AddWithValue("@nom", contribuyente.Nombre);
                        comando.Parameters.AddWithValue("@ape", contribuyente.Apellido);
                        comando.Parameters.AddWithValue("@nac", contribuyente.Nacionalidad);
                        comando.Parameters.AddWithValue("@dir", contribuyente.Direccion);
                        comando.Parameters.AddWithValue("@idC", contribuyente.IdComuna);

                        comando.ExecuteNonQuery();

                        string mensaje = idContribuyenteSeleccionado > 0
                            ? $"Los datos de {txtNombre.Text} {txtApellido.Text} han sido actualizados."
                            : $"El contribuyente {txtNombre.Text} {txtApellido.Text} fue registrado correctamente.";

                        MessageBox.Show(mensaje,
                                        "Operación Exitosa",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);

                        LimpiarCampos();
                        CargarComboComunas();
                        CargarComboBusqueda();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en el procesamiento de datos: " + ex.Message,
                                "Inconsistencia de Datos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void cmbBuscarContribuyente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBuscarContribuyente.SelectedValue != null && cmbBuscarContribuyente.SelectedIndex != -1)
            {
                try
                {
                    if (int.TryParse(cmbBuscarContribuyente.SelectedValue.ToString(), out idContribuyenteSeleccionado))
                    {
                        using (MySqlConnection conexion = Conexion.AbrirConexion())
                        {
                            string sql = "SELECT * FROM contribuyente WHERE id = @id";
                            MySqlCommand comando = new MySqlCommand(sql, conexion);
                            comando.Parameters.AddWithValue("@id", idContribuyenteSeleccionado);

                            using (MySqlDataReader lector = comando.ExecuteReader())
                            {
                                if (lector.Read())
                                {
                                    txtRut.Text = lector["rut"].ToString();
                                    txtNombre.Text = lector["nombre"].ToString();
                                    txtApellido.Text = lector["apellido"].ToString();
                                    txtNacionalidad.Text = lector["nacionalidad"].ToString();
                                    txtDireccion.Text = lector["direccion"].ToString();
                                    cmbComunas.SelectedValue = lector["id_comuna"];

                                    // Bloqueo de edición de identificador único
                                    txtRut.Enabled = false;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al recuperar el registro seleccionado: " + ex.Message, "Inconsistencia de Datos");
                }
            }
        }

        private void LimpiarCampos()
        {
            txtRut.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtNacionalidad.Clear();
            txtDireccion.Clear();
            cmbComunas.SelectedIndex = -1;
            cmbBuscarContribuyente.SelectedIndex = -1;
            idContribuyenteSeleccionado = 0;
            txtRut.Enabled = true;
        }

        private void btnEliminarContribuyente_Click(object sender, EventArgs e)
        {
            if (idContribuyenteSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un registro para eliminar.", "Aviso");
                return;
            }

            string nombreBorrado = txtNombre.Text + " " + txtApellido.Text;

            DialogResult confirmacion = MessageBox.Show($"¿Desea eliminar de forma permanente a {nombreBorrado}?\nEsta acción no se puede deshacer.",
                                                       "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conexion = Conexion.AbrirConexion())
                    {
                        // Verificación de integridad referencial antes de la eliminación
                        string sqlCheck = "SELECT COUNT(*) FROM vehiculo WHERE id_contribuyente = @id";
                        MySqlCommand cmdCheck = new MySqlCommand(sqlCheck, conexion);
                        cmdCheck.Parameters.AddWithValue("@id", idContribuyenteSeleccionado);
                        int cantidadVehiculos = Convert.ToInt32(cmdCheck.ExecuteScalar());

                        if (cantidadVehiculos > 0)
                        {
                            MessageBox.Show($"Restricción de integridad: No se puede eliminar al contribuyente debido a que posee {cantidadVehiculos} vehículo(s) asociados.",
                                            "Acción Bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return;
                        }

                        string sql = "DELETE FROM contribuyente WHERE id = @id";
                        MySqlCommand cmd = new MySqlCommand(sql, conexion);
                        cmd.Parameters.AddWithValue("@id", idContribuyenteSeleccionado);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show($"Registro eliminado con éxito.", "Baja Confirmada");
                        LimpiarCampos();
                        CargarComboBusqueda();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error durante el proceso de eliminación: " + ex.Message, "Inconsistencia de Datos");
                }
            }
        }

        private void txtRut_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBuscarRut_Click(object sender, EventArgs e)
        {
            txtRut.Text = FormatearRutPrueba(txtRut.Text);
            string rutBusqueda = txtRut.Text.Trim().ToUpper();

            if (string.IsNullOrWhiteSpace(rutBusqueda))
            {
                MessageBox.Show("Debe ingresar un RUT para realizar la búsqueda.",
                                "Campo requerido",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarRutPrueba(rutBusqueda))
            {
                MessageBox.Show("El RUT ingresado debe tener un formato similar a 27172567-1 o 271725671.",
                                "Formato de RUT inválido",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                txtRut.Focus();
                return;
            }

            try
            {
                using (MySqlConnection conexion = Conexion.AbrirConexion())
                {
                    if (conexion == null) return;

                    string sql = "SELECT * FROM contribuyente WHERE rut = @rut LIMIT 1";

                    using (MySqlCommand comando = new MySqlCommand(sql, conexion))
                    {
                        comando.Parameters.AddWithValue("@rut", rutBusqueda);

                        using (MySqlDataReader lector = comando.ExecuteReader())
                        {
                            if (lector.Read())
                            {
                                idContribuyenteSeleccionado = Convert.ToInt32(lector["id"]);

                                txtRut.Text = lector["rut"].ToString();
                                txtNombre.Text = lector["nombre"].ToString();
                                txtApellido.Text = lector["apellido"].ToString();
                                txtNacionalidad.Text = lector["nacionalidad"].ToString();
                                txtDireccion.Text = lector["direccion"].ToString();

                                if (lector["id_comuna"] != DBNull.Value)
                                {
                                    cmbComunas.SelectedValue = lector["id_comuna"];
                                }

                                txtRut.Enabled = false;

                                MessageBox.Show("Contribuyente encontrado. Puede modificar sus datos si lo necesita.",
                                                "Registro encontrado",
                                                MessageBoxButtons.OK,
                                                MessageBoxIcon.Information);
                            }
                            else
                            {
                                idContribuyenteSeleccionado = 0;

                                txtNombre.Clear();
                                txtApellido.Clear();
                                txtNacionalidad.Clear();
                                txtDireccion.Clear();

                                cmbComunas.SelectedIndex = -1;
                                cmbComunas.Text = "";

                                txtRut.Text = rutBusqueda;
                                txtRut.Enabled = true;

                                MessageBox.Show("El RUT ingresado no existe. Complete los datos para guardar el nuevo contribuyente.",
                                                "Registro no encontrado",
                                                MessageBoxButtons.OK,
                                                MessageBoxIcon.Information);

                                txtNombre.Focus();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar el contribuyente: " + ex.Message,
                                "Inconsistencia de Datos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarContribuyente_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            txtRut.Focus();
        }
    }
}