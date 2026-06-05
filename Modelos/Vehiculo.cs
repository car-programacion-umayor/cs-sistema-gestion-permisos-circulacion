namespace SistemaPermisosCirculacion.Modelos
{
    public class Vehiculo
    {
        public int Id { get; set; }
        public string Patente { get; set; }
        public int IdMarca { get; set; }
        public int IdModelo { get; set; }
        public string Color { get; set; }
        public int Anio { get; set; }
        public int IdContribuyente { get; set; }
    }
}