using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SistemaPermisosCirculacion.Datos;
using SistemaPermisosCirculacion.Modelos;

namespace SistemaPermisosCirculacion.Vistas
{
    public partial class UC_Consultas : UserControl
    {
        public UC_Consultas()
        {
            InitializeComponent();
            CargarDatosIniciales();
        }

        private void CargarDatosIniciales()
        {
            CargarComboContribuyentes();
            CargarComboVehiculos();
        }

        private void CargarComboContribuyentes()
        {
            try
            {
                using (MySqlConnection con = Conexion.AbrirConexion())
                {
                    if (con == null) return;
                    string sql = "SELECT id, CONCAT(rut, ' - ', nombre, ' ', apellido) AS info FROM contribuyente ORDER BY rut ASC";
                    MySqlDataAdapter adp = new MySqlDataAdapter(sql, con);
                    DataTable dt = new DataTable();
                    adp.Fill(dt);

                    cbmConsultaRut.SelectedIndexChanged -= cbmConsultaRut_SelectedIndexChanged;
                    cbmConsultaRut.DataSource = dt;
                    cbmConsultaRut.ValueMember = "id";
                    cbmConsultaRut.DisplayMember = "info";
                    cbmConsultaRut.SelectedIndex = -1;
                    cbmConsultaRut.SelectedIndexChanged += cbmConsultaRut_SelectedIndexChanged;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar listado de contribuyentes: " + ex.Message, "Inconsistencia de Evidencia");
            }
        }

        private void CargarComboVehiculos()
        {
            try
            {
                using (MySqlConnection con = Conexion.AbrirConexion())
                {
                    if (con == null) return;
                    string sql = "SELECT id, patente FROM vehiculo ORDER BY patente ASC";
                    MySqlDataAdapter adp = new MySqlDataAdapter(sql, con);
                    DataTable dt = new DataTable();
                    adp.Fill(dt);

                    cmbConsultaPatente.SelectedIndexChanged -= cmbConsultaPatente_SelectedIndexChanged;
                    cmbConsultaPatente.DataSource = dt;
                    cmbConsultaPatente.ValueMember = "id";
                    cmbConsultaPatente.DisplayMember = "patente";
                    cmbConsultaPatente.SelectedIndex = -1;
                    cmbConsultaPatente.SelectedIndexChanged += cmbConsultaPatente_SelectedIndexChanged;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar listado de vehículos: " + ex.Message, "Inconsistencia de Evidencia");
            }
        }

        private void cbmConsultaRut_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbmConsultaRut.SelectedValue != null && int.TryParse(cbmConsultaRut.SelectedValue.ToString(), out int id))
            {
                ConsultarPorContribuyente(id);
            }
        }

        private void cmbConsultaPatente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbConsultaPatente.SelectedIndex != -1 && cmbConsultaPatente.SelectedValue != null)
            {
                if (int.TryParse(cmbConsultaPatente.SelectedValue.ToString(), out int idVehiculo))
                {
                    ConsultarPorVehiculo(idVehiculo);
                }
            }
        }

        private void ConsultarPorContribuyente(int id)
        {
            string sql = @"SELECT 
                            c.rut AS rut, 
                            CONCAT(c.nombre, ' ', c.apellido) AS nombreCompleto, 
                            c.nacionalidad AS nacionalidad, 
                            c.direccion AS direccion,
                            co.nombre AS comuna, 
                            v.patente AS patente,
                            ma.nombre AS marca,
                            mo.nombre AS modelo,
                            v.color AS color,
                            v.anio AS anio
                           FROM contribuyente c
                           INNER JOIN comuna co ON c.id_comuna = co.id
                           LEFT JOIN vehiculo v ON c.id = v.id_contribuyente
                           LEFT JOIN marca ma ON v.id_marca = ma.id
                           LEFT JOIN modelo mo ON v.id_modelo = mo.id
                           WHERE c.id = @id";
            LlenarGrid(sql, id, dgvDatosContribuyente);
        }

        private void ConsultarPorVehiculo(int id)
        {
            string sql = @"SELECT 
                            v.patente AS patente, 
                            ma.nombre AS marca, 
                            mo.nombre AS modelo, 
                            v.anio AS anio, 
                            v.color AS color,
                            c.rut AS rut, 
                            CONCAT(c.nombre, ' ', c.apellido) AS nombreCompleto,
                            c.nacionalidad AS nacionalidad,
                            c.direccion AS direccion,
                            co.nombre AS comuna
                           FROM vehiculo v
                           INNER JOIN marca ma ON v.id_marca = ma.id
                           INNER JOIN modelo mo ON v.id_modelo = mo.id
                           INNER JOIN contribuyente c ON v.id_contribuyente = c.id
                           INNER JOIN comuna co ON c.id_comuna = co.id
                           WHERE v.id = @id";
            LlenarGrid(sql, id, dgvDatosVehiculo);
        }

        private void LlenarGrid(string sql, int id, DataGridView grid)
        {
            try
            {
                using (MySqlConnection con = Conexion.AbrirConexion())
                {
                    if (con == null) return;
                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@id", id);

                    List<InfoDetallada> resultados = new List<InfoDetallada>();

                    using (MySqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            InfoDetallada item = new InfoDetallada();
                            item.Rut = rd.HasColumn("rut") ? rd["rut"].ToString() : "N/A";
                            item.NombreCompleto = rd.HasColumn("nombreCompleto") ? rd["nombreCompleto"].ToString() : "N/A";
                            item.Nacionalidad = rd.HasColumn("nacionalidad") ? rd["nacionalidad"].ToString() : "N/A";
                            item.Direccion = rd.HasColumn("direccion") ? rd["direccion"].ToString() : "N/A";
                            item.Comuna = rd.HasColumn("comuna") ? rd["comuna"].ToString() : "N/A";
                            item.Patente = rd.HasColumn("patente") ? rd["patente"].ToString() : "N/A";
                            item.Marca = rd.HasColumn("marca") ? rd["marca"].ToString() : "N/A";
                            item.Modelo = rd.HasColumn("modelo") ? rd["modelo"].ToString() : "N/A";
                            item.Color = rd.HasColumn("color") ? rd["color"].ToString() : "N/A";
                            item.Anio = rd.HasColumn("anio") && rd["anio"] != DBNull.Value ? Convert.ToInt32(rd["anio"]) : 0;
                            resultados.Add(item);
                        }
                    }

                    grid.DataSource = null;
                    grid.DataSource = resultados;
                    FormatearVisualizacion(grid);

                    grid.ReadOnly = true;
                    grid.AllowUserToAddRows = false;
                    grid.RowHeadersVisible = false;
                    grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Inconsistencia de Evidencia");
            }
        }

        /// <summary>
        /// Ajusta los encabezados y dimensiones de las celdas para asegurar la legibilidad de la información.
        /// </summary>
        private void FormatearVisualizacion(DataGridView grid)
        {
            if (grid.Columns.Count > 0)
            {
                // Configuración de estilo para permitir saltos de línea en encabezados
                grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
                grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

                // Definición de encabezados con salto de línea
                if (grid.Columns["Rut"] != null) grid.Columns["Rut"].HeaderText = "RUT";
                if (grid.Columns["NombreCompleto"] != null) grid.Columns["NombreCompleto"].HeaderText = "Nombre\nCompleto";
                if (grid.Columns["Nacionalidad"] != null) grid.Columns["Nacionalidad"].HeaderText = "Nacionalidad";
                if (grid.Columns["Direccion"] != null) grid.Columns["Direccion"].HeaderText = "Dirección";
                if (grid.Columns["Comuna"] != null) grid.Columns["Comuna"].HeaderText = "Comuna";
                if (grid.Columns["Patente"] != null) grid.Columns["Patente"].HeaderText = "Patente";
                if (grid.Columns["Marca"] != null) grid.Columns["Marca"].HeaderText = "Marca";
                if (grid.Columns["Modelo"] != null) grid.Columns["Modelo"].HeaderText = "Modelo";
                if (grid.Columns["Color"] != null) grid.Columns["Color"].HeaderText = "Color";
                if (grid.Columns["Anio"] != null) grid.Columns["Anio"].HeaderText = "Año";

                // Configuración de redimensionamiento base
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                grid.ScrollBars = ScrollBars.Vertical;

                if (grid.Columns["NombreCompleto"] != null)
                {
                    grid.Columns["NombreCompleto"].MinimumWidth = 100;
                    grid.Columns["NombreCompleto"].FillWeight = 100;
                }

                if (grid.Columns["Direccion"] != null) grid.Columns["Direccion"].FillWeight = 130;
                if (grid.Columns["Nacionalidad"] != null) grid.Columns["Nacionalidad"].MinimumWidth = 85;

                // Ajuste automático para columnas de datos cortos
                string[] columnasCortas = { "Rut", "Patente", "Anio", "Color", "Marca", "Modelo" };
                foreach (string colName in columnasCortas)
                {
                    if (grid.Columns[colName] != null)
                    {
                        grid.Columns[colName].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                    }
                }
            }
        }

    }

    public static class DataReaderExtensions
    {
        public static bool HasColumn(this IDataRecord dr, string columnName)
        {
            for (int i = 0; i < dr.FieldCount; i++)
            {
                if (dr.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }
    }
} 