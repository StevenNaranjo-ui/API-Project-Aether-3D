namespace ProjectAether3D.Models.Entities
{
    public class PartidaGuardada
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int NivelActual { get; set; } = 1;
        public int PuntajeTotal { get; set; } = 0;
        public int TiempoTotalSegundos { get; set; } = 0;
        public bool Completado { get; set; } = false;
        public DateTime FechaGuardado { get; set; } = DateTime.UtcNow;

        public Usuario? Usuario { get; set; }
    }
}