namespace ProjectAether3D.Models.Entities
{
    public class Logro
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Condicion { get; set; } = string.Empty;
        public string IconoUrl { get; set; } = string.Empty;

        public ICollection<LogroUsuario> Usuarios { get; set; } = new List<LogroUsuario>();
    }

    public class LogroUsuario
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int LogroId { get; set; }
        public DateTime FechaDesbloqueo { get; set; } = DateTime.UtcNow;

        public Usuario? Usuario { get; set; }
        public Logro? Logro { get; set; }
    }
}