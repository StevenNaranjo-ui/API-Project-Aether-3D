namespace ProjectAether3D.Models.Entities
{
    public class Nivel
    {
        public int Id { get; set; }
        public int Numero { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string TipoDesafio { get; set; } = string.Empty;
        public string CodigoSolucion { get; set; } = string.Empty;

        public ICollection<ProgresoNivel> Progresos { get; set; } = new List<ProgresoNivel>();
        public ICollection<IntentoDesafio> Intentos { get; set; } = new List<IntentoDesafio>();
    }
}