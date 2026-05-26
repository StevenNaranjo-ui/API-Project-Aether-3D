namespace ProjectAether3D.Models.Entities
{
    public class ProgresoNivel
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int NivelId { get; set; }
        public bool Completado { get; set; } = false;
        public int TotalIntentos { get; set; } = 0;
        public int TiempoResolucionSegundos { get; set; } = 0;
        public DateTime? FechaCompletado { get; set; }

        public Usuario? Usuario { get; set; }
        public Nivel? Nivel { get; set; }
    }
}