namespace ProjectAether3D.Models.Entities
{
    public class Tema
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string ImagenUrl { get; set; } = string.Empty;
        public bool EsPorDefecto { get; set; } = false;

        public ICollection<TemaUsuario> Usuarios { get; set; } = new List<TemaUsuario>();
    }

    public class TemaUsuario
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int TemaId { get; set; }
        public DateTime FechaDesbloqueo { get; set; } = DateTime.UtcNow;

        public Usuario? Usuario { get; set; }
        public Tema? Tema { get; set; }
    }
}