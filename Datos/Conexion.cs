using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace SistemaPermisosCirculacion.Datos
{
    /// <summary>
    /// Gestiona la conectividad con el motor de base de datos MySQL.
    /// </summary>
    public class Conexion
    {
        // Configuración de parámetros de conexión para el servidor local
        private static string cadena = "Server=localhost; Database=db_permisocirculacion; Uid=root; Pwd=;";

        /// <summary>
        /// Establece y abre una conexión con el servidor de base de datos.
        /// </summary>
        /// <returns>Instancia de MySqlConnection abierta o null si ocurre una excepción.</returns>
        public static MySqlConnection AbrirConexion()
        {
            MySqlConnection conectar = new MySqlConnection(cadena);
            try
            {
                // Verificación del estado de la conexión antes de la apertura
                if (conectar.State != System.Data.ConnectionState.Open)
                {
                    conectar.Open();
                }
                return conectar;
            }
            catch (MySqlException ex)
            {
                // Gestión de errores específicos de conectividad mediante códigos de error MySQL
                string mensajeError = "Inconsistencia de Evidencia: ";

                switch (ex.Number)
                {
                    case 0:
                        mensajeError += "No es posible establecer conexión con el servidor. Verifique los servicios de red.";
                        break;
                    case 1045:
                        mensajeError += "Credenciales de acceso a la base de datos no válidas.";
                        break;
                    default:
                        mensajeError += ex.Message;
                        break;
                }

                MessageBox.Show(mensajeError, "Fallo de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de infraestructura en el acceso a datos: " + ex.Message, "Inconsistencia de Evidencia");
                return null;
            }
        }
    }
}