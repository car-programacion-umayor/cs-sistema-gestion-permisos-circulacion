using System;
using System.Collections;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SistemaPermisosCirculacion.Datos;

namespace SistemaPermisosCirculacion.Vistas
{
    /// <summary>
    /// Módulo para la gestión y administración de registros de vehículos.
    /// </summary>
    public partial class UC_Vehiculos : UserControl
    {
        private int idVehiculoSeleccionado = 0;

        public UC_Vehiculos()
        {
            InitializeComponent();

            cmbMarca.DropDownStyle = ComboBoxStyle.DropDown;
            cmbModelo.DropDownStyle = ComboBoxStyle.DropDown;

            CargarComboPropietarios();
            CargarComboBusqueda();
            CargarMarcas();
            LimpiarCampos();
        }

        private void CargarMarcas()
        {
            try
            {
                using (MySqlConnection conexion = Conexion.AbrirConexion())
                {
                    string sql = "SELECT id, nombre FROM marca ORDER BY nombre ASC";
                    MySqlDataAdapter adp = new MySqlDataAdapter(sql, conexion);
                    DataTable dt = new DataTable();
                    adp.Fill(dt);

                    cmbMarca.DataSource = null;
                    cmbMarca.ValueMember = "id";
                    cmbMarca.DisplayMember = "nombre";
                    cmbMarca.DataSource = dt;
                    cmbMarca.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar catálogo de marcas: " + ex.Message, "Inconsistencia de Datos");
            }
        }

        private void cmbMarca_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Carga modelos solo si se seleccionó una marca existente
            if (cmbMarca.SelectedValue != null && cmbMarca.SelectedIndex != -1)
            {
                if (int.TryParse(cmbMarca.SelectedValue.ToString(), out int idMarca))
                {
                    CargarModelosPorMarca(idMarca);
                }
            }
            else
            {
                // Si el usuario escribe una marca nueva, no hay modelos asociados aún
                cmbModelo.DataSource = null;
                cmbModelo.Text = "";
            }
        }
        private int ObtenerORegistrarMarca(MySqlConnection conexion, string nombreMarca)
        {
            nombreMarca = nombreMarca.Trim();

            if (string.IsNullOrWhiteSpace(nombreMarca))
            {
                throw new Exception("Debe ingresar o seleccionar una marca.");
            }

            string sqlBuscar = "SELECT id FROM marca WHERE LOWER(nombre) = LOWER(@nombre) LIMIT 1";

            using (MySqlCommand cmdBuscar = new MySqlCommand(sqlBuscar, conexion))
            {
                cmdBuscar.Parameters.AddWithValue("@nombre", nombreMarca);

                object resultado = cmdBuscar.ExecuteScalar();

                if (resultado != null)
                {
                    return Convert.ToInt32(resultado);
                }
            }

            string sqlInsertar = "INSERT INTO marca (nombre) VALUES (@nombre); SELECT LAST_INSERT_ID();";

            using (MySqlCommand cmdInsertar = new MySqlCommand(sqlInsertar, conexion))
            {
                cmdInsertar.Parameters.AddWithValue("@nombre", nombreMarca);

                int nuevoId = Convert.ToInt32(cmdInsertar.ExecuteScalar());

                return nuevoId;
            }
        }
        private int ObtenerORegistrarModelo(MySqlConnection conexion, string nombreModelo, int idMarca)
        {
            nombreModelo = nombreModelo.Trim();

            if (string.IsNullOrWhiteSpace(nombreModelo))
            {
                throw new Exception("Debe ingresar o seleccionar un modelo.");
            }

            string sqlBuscar = @"SELECT id 
                         FROM modelo 
                         WHERE LOWER(nombre) = LOWER(@nombre) 
                         AND id_marca = @idMarca 
                         LIMIT 1";

            using (MySqlCommand cmdBuscar = new MySqlCommand(sqlBuscar, conexion))
            {
                cmdBuscar.Parameters.AddWithValue("@nombre", nombreModelo);
                cmdBuscar.Parameters.AddWithValue("@idMarca", idMarca);

                object resultado = cmdBuscar.ExecuteScalar();

                if (resultado != null)
                {
                    return Convert.ToInt32(resultado);
                }
            }

            string sqlInsertar = @"INSERT INTO modelo (nombre, id_marca) 
                           VALUES (@nombre, @idMarca); 
                           SELECT LAST_INSERT_ID();";

            using (MySqlCommand cmdInsertar = new MySqlCommand(sqlInsertar, conexion))
            {
                cmdInsertar.Parameters.AddWithValue("@nombre", nombreModelo);
                cmdInsertar.Parameters.AddWithValue("@idMarca", idMarca);

                int nuevoId = Convert.ToInt32(cmdInsertar.ExecuteScalar());

                return nuevoId;
            }
        }
        private void CargarModelosPorMarca(int idMarca)
        {
            try
            {
                using (MySqlConnection conexion = Conexion.AbrirConexion())
                {
                    string sql = "SELECT id, nombre FROM modelo WHERE id_marca = @idM ORDER BY nombre ASC";
                    MySqlCommand cmd = new MySqlCommand(sql, conexion);
                    cmd.Parameters.AddWithValue("@idM", idMarca);
                    MySqlDataAdapter adp = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adp.Fill(dt);

                    cmbModelo.DataSource = null;
                    cmbModelo.ValueMember = "id";
                    cmbModelo.DisplayMember = "nombre";
                    cmbModelo.DataSource = dt;
                    cmbModelo.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar modelos vinculados: " + ex.Message, "Inconsistencia de Datos");
            }
        }

        private void CargarComboPropietarios()
        {
            try
            {
                using (MySqlConnection conexion = Conexion.AbrirConexion())
                {
                    if (conexion != null)
                    {
                        string sql = "SELECT id, CONCAT(nombre, ' ', apellido, ' - ', rut) AS info_completa FROM contribuyente ORDER BY nombre ASC";
                        MySqlDataAdapter adaptador = new MySqlDataAdapter(sql, conexion);
                        DataTable dt = new DataTable();
                        adaptador.Fill(dt);

                        cmbPropietarioVehiculo.DataSource = null;
                        cmbPropietarioVehiculo.ValueMember = "id";
                        cmbPropietarioVehiculo.DisplayMember = "info_completa";
                        cmbPropietarioVehiculo.DataSource = dt;
                        cmbPropietarioVehiculo.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fallo al cargar registros de propietarios: " + ex.Message, "Inconsistencia de Datos");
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
                        string sql = "SELECT id, patente FROM vehiculo";
                        MySqlDataAdapter adaptador = new MySqlDataAdapter(sql, conexion);
                        DataTable dt = new DataTable();
                        adaptador.Fill(dt);

                        cmbBuscarVehiculo.SelectedIndexChanged -= cmbBuscarVehiculo_SelectedIndexChanged;
                        cmbBuscarVehiculo.DataSource = null;
                        cmbBuscarVehiculo.ValueMember = "id";
                        cmbBuscarVehiculo.DisplayMember = "patente";
                        cmbBuscarVehiculo.DataSource = dt;
                        cmbBuscarVehiculo.SelectedIndex = -1;
                        cmbBuscarVehiculo.SelectedIndexChanged += cmbBuscarVehiculo_SelectedIndexChanged;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el buscador de registros: " + ex.Message, "Inconsistencia de Datos");
            }
        }

        private void btnGuardarVehiculo_Click(object sender, EventArgs e)
        {
            // Verificación de campos obligatorios para el registro del vehículo
            if (string.IsNullOrWhiteSpace(mtxPatente.Text) ||
                cmbPropietarioVehiculo.SelectedValue == null ||
                string.IsNullOrWhiteSpace(cmbMarca.Text) ||
                string.IsNullOrWhiteSpace(cmbModelo.Text) ||
                string.IsNullOrWhiteSpace(txtColor.Text))
            {
                MessageBox.Show("Debe completar toda la información requerida (Patente, Propietario, Marca, Modelo y Color).",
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

                    int idMarca = ObtenerORegistrarMarca(conexion, cmbMarca.Text);
                    int idModelo = ObtenerORegistrarModelo(conexion, cmbModelo.Text, idMarca);

                    // Instanciación del modelo para transporte de datos
                    Modelos.Vehiculo vehiculo = new Modelos.Vehiculo
                    {
                        Patente = mtxPatente.Text.ToUpper().Trim(),
                        IdMarca = idMarca,
                        IdModelo = idModelo,
                        Color = txtColor.Text.Trim(),
                        Anio = dtpAnio.Value.Year,
                        IdContribuyente = Convert.ToInt32(cmbPropietarioVehiculo.SelectedValue)
                    };

                    using (MySqlCommand comando = new MySqlCommand())
                    {
                        comando.Connection = conexion;

                        if (idVehiculoSeleccionado > 0)
                        {
                            // Actualización de registro existente
                            comando.CommandText = @"UPDATE vehiculo 
                                            SET id_marca=@mar, 
                                                id_modelo=@mod, 
                                                color=@col, 
                                                anio=@ani, 
                                                id_contribuyente=@idD 
                                            WHERE id=@idV";

                            comando.Parameters.AddWithValue("@idV", idVehiculoSeleccionado);
                        }
                        else
                        {
                            // Inserción de nuevo registro
                            comando.CommandText = @"INSERT INTO vehiculo 
                                            (patente, id_marca, id_modelo, color, anio, id_contribuyente) 
                                            VALUES 
                                            (@pat, @mar, @mod, @col, @ani, @idD)";

                            comando.Parameters.AddWithValue("@pat", vehiculo.Patente);
                        }

                        comando.Parameters.AddWithValue("@mar", vehiculo.IdMarca);
                        comando.Parameters.AddWithValue("@mod", vehiculo.IdModelo);
                        comando.Parameters.AddWithValue("@col", vehiculo.Color);
                        comando.Parameters.AddWithValue("@ani", vehiculo.Anio);
                        comando.Parameters.AddWithValue("@idD", vehiculo.IdContribuyente);

                        comando.ExecuteNonQuery();

                        string mensaje = idVehiculoSeleccionado > 0
                            ? $"Los datos del vehículo patente {mtxPatente.Text.ToUpper()} han sido actualizados."
                            : $"El vehículo patente {mtxPatente.Text.ToUpper()} fue registrado exitosamente.";

                        MessageBox.Show(mensaje,
                                        "Operación Exitosa",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);

                        CargarMarcas();
                        CargarComboBusqueda();
                        LimpiarCampos();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en el procesamiento de persistencia: " + ex.Message,
                                "Inconsistencia de Datos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }



        private void btnEliminarVehiculo_Click(object sender, EventArgs e)
        {
            if (idVehiculoSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un registro para proceder con la eliminación.", "Aviso");
                return;
            }

            string patenteBorrada = mtxPatente.Text.ToUpper();

            // Validación de intención para remoción de datos
            if (MessageBox.Show($"¿Confirma la eliminación permanente del vehículo patente {patenteBorrada}?\nEsta acción es irreversible.",
                                "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conexion = Conexion.AbrirConexion())
                    {
                        string sql = "DELETE FROM vehiculo WHERE id = @id";
                        MySqlCommand cmd = new MySqlCommand(sql, conexion);
                        cmd.Parameters.AddWithValue("@id", idVehiculoSeleccionado);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show($"Registro eliminado correctamente.", "Operación Finalizada");

                        CargarComboBusqueda();
                        LimpiarCampos();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error durante el proceso de eliminación: " + ex.Message, "Inconsistencia de Datos");
                }
            }
        }

        private void LimpiarCampos()
        {
            mtxPatente.Clear();
            txtColor.Clear();
            dtpAnio.Value = DateTime.Now;
            cmbPropietarioVehiculo.SelectedIndex = -1;
            cmbBuscarVehiculo.SelectedIndex = -1;
            cmbMarca.SelectedIndex = -1;
            cmbModelo.DataSource = null;
            idVehiculoSeleccionado = 0;
            mtxPatente.Enabled = true;
        }

        private void cmbBuscarVehiculo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBuscarVehiculo.SelectedValue != null && cmbBuscarVehiculo.SelectedIndex != -1)
            {
                try
                {
                    if (int.TryParse(cmbBuscarVehiculo.SelectedValue.ToString(), out int idDetectado))
                    {
                        idVehiculoSeleccionado = idDetectado;

                        using (MySqlConnection conexion = Conexion.AbrirConexion())
                        {
                            if (conexion == null) return;
                            string sql = "SELECT * FROM vehiculo WHERE id = @id";
                            MySqlCommand comando = new MySqlCommand(sql, conexion);
                            comando.Parameters.AddWithValue("@id", idVehiculoSeleccionado);

                            using (MySqlDataReader lector = comando.ExecuteReader())
                            {
                                if (lector.Read())
                                {
                                    mtxPatente.Text = lector["patente"].ToString();
                                    txtColor.Text = lector["color"].ToString();
                                    cmbMarca.SelectedValue = lector["id_marca"];

                                    CargarModelosPorMarca(Convert.ToInt32(lector["id_marca"]));
                                    cmbModelo.SelectedValue = lector["id_modelo"];

                                    int anioRecuperado = Convert.ToInt32(lector["anio"]);
                                    dtpAnio.Value = new DateTime(anioRecuperado, 1, 1);

                                    cmbPropietarioVehiculo.SelectedValue = lector["id_contribuyente"];

                                    // Restricción de edición de clave primaria (Patente)
                                    mtxPatente.Enabled = false;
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

        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            mtxPatente.Focus();
        }
    }
}