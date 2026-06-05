namespace SistemaPermisosCirculacion.Modelos
{
    public class Contribuyente
    {
        public int Id { get; set; }
        public string Rut { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Nacionalidad { get; set; }
        public string Direccion { get; set; }
        public int IdComuna { get; set; }
    }
}