namespace SistemaPermisosCirculacion.Modelos
{
    public class InfoDetallada
    {
        // Datos del Contribuyente
        public string Rut { get; set; }
        public string NombreCompleto { get; set; }
        public string Nacionalidad { get; set; }
        public string Direccion { get; set; }
        public string Comuna { get; set; }

        // Datos del Vehículo
        public string Patente { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Color { get; set; }
        public int Anio { get; set; }
    }
}