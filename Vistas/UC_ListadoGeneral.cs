using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SistemaPermisosCirculacion.Datos;
using SistemaPermisosCirculacion.Modelos;

namespace SistemaPermisosCirculacion.Vistas
{
    /// <summary>
    /// Módulo encargado de generar y visualizar el reporte consolidado de contribuyentes y vehículos.
    /// </summary>
    public partial class UC_ListadoGeneral : UserControl
    {
        public UC_ListadoGeneral()
        {
            InitializeComponent();
            CargarListadoMaestro();
        }

        private void CargarListadoMaestro()
        {
            try
            {
                using (MySqlConnection con = Conexion.AbrirConexion())
                {
                    // Validación de disponibilidad de la conexión
                    if (con == null) return;

                    // Consulta SQL para la obtención de datos relacionados mediante uniones (JOINs)
                    string sql = @"SELECT 
                                    c.rut, 
                                    CONCAT(c.nombre, ' ', c.apellido) AS nombreCompleto,
                                    c.nacionalidad,
                                    c.direccion,
                                    co.nombre AS comuna,
                                    v.patente, 
                                    ma.nombre AS marca, 
                                    mo.nombre AS modelo, 
                                    v.anio,
                                    v.color
                                   FROM contribuyente c
                                   INNER JOIN comuna co ON c.id_comuna = co.id
                                   LEFT JOIN vehiculo v ON c.id = v.id_contribuyente
                                   LEFT JOIN marca ma ON v.id_marca = ma.id
                                   LEFT JOIN modelo mo ON v.id_modelo = mo.id
                                   ORDER BY c.apellido ASC";

                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    List<InfoDetallada> listaReporte = new List<InfoDetallada>();

                    using (MySqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            // Mapeo de la base de datos hacia el modelo InfoDetallada
                            InfoDetallada item = new InfoDetallada
                            {
                                Rut = rd["rut"].ToString(),
                                NombreCompleto = rd["nombreCompleto"].ToString(),
                                Nacionalidad = rd["nacionalidad"].ToString(),
                                Direccion = rd["direccion"].ToString(),
                                Comuna = rd["comuna"].ToString(),
                                Patente = rd["patente"]?.ToString() ?? "N/A",
                                Marca = rd["marca"]?.ToString() ?? "N/A",
                                Modelo = rd["modelo"]?.ToString() ?? "N/A",
                                Anio = rd["anio"] != DBNull.Value ? Convert.ToInt32(rd["anio"]) : 0,
                                Color = rd["color"]?.ToString() ?? "N/A"
                            };
                            listaReporte.Add(item);
                        }
                    }

                    // Vinculación de la lista de modelos con el control de visualización
                    dgvListadoGeneral.DataSource = null; // Limpieza previa para refrescar columnas
                    dgvListadoGeneral.DataSource = listaReporte;

                    // Formateo de columnas para presentación profesional
                    FormatearColumnas();

                    // Actualización del contador de registros en la interfaz
                    int total = listaReporte.Count;
                    lblTotalRegistros.Text = $"Registros integrados en el sistema central: {total}";

                    // Ajuste visual del indicador de estado según la cantidad de datos recuperados
                    lblTotalRegistros.ForeColor = (total > 0) ? Color.DarkBlue : Color.DarkRed;

                    // Configuración del control DataGridView para una visualización de solo lectura
                    dgvListadoGeneral.ReadOnly = true;
                    dgvListadoGeneral.AllowUserToAddRows = false;
                    dgvListadoGeneral.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgvListadoGeneral.RowHeadersVisible = false;
                }
            }
            catch (Exception ex)
            {
                // Gestión de errores en la recuperación de la información consolidada
                MessageBox.Show("Error al recuperar el archivo maestro: " + ex.Message, "Inconsistencia de Datos");
            }
        }

        /// <summary>
        /// Configuración estética de las columnas para optimizar la visualización de la información.
        /// </summary>
        private void FormatearColumnas()
        {
            if (dgvListadoGeneral.Columns.Count > 0)
            {
                dgvListadoGeneral.Columns["Rut"].HeaderText = "RUT";
                dgvListadoGeneral.Columns["NombreCompleto"].HeaderText = "Nombre Completo";
                dgvListadoGeneral.Columns["Nacionalidad"].HeaderText = "Nacionalidad";
                dgvListadoGeneral.Columns["Direccion"].HeaderText = "Dirección";
                dgvListadoGeneral.Columns["Comuna"].HeaderText = "Comuna";
                dgvListadoGeneral.Columns["Patente"].HeaderText = "Patente";
                dgvListadoGeneral.Columns["Marca"].HeaderText = "Marca";
                dgvListadoGeneral.Columns["Modelo"].HeaderText = "Modelo";
                dgvListadoGeneral.Columns["Anio"].HeaderText = "Año";
                dgvListadoGeneral.Columns["Color"].HeaderText = "Color";

                // Ajuste de anchos dinámicos
                dgvListadoGeneral.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvListadoGeneral.Columns["NombreCompleto"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }
    }
}