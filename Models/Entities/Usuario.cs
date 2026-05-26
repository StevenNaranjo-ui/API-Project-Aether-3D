namespace ProjectAether3D.Models.Entities
{
    public class Usuario
    {
        public int Id { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // Contraseña (luego puedes encriptarla si añades autenticación real)
        public string Password { get; set; } = string.Empty;

        // Relación 1 a 1 con PartidaGuardada (requerido por tu AppDbContext)
        public PartidaGuardada? Partida { get; set; }

        // Relaciones de 1 a muchos con las demás tablas de tu juego
        public ICollection<ProgresoNivel> Progresos { get; set; } = new List<ProgresoNivel>();
        public ICollection<IntentoDesafio> Intentos { get; set; } = new List<IntentoDesafio>();
        public ICollection<LogroUsuario> LogrosUsuarios { get; set; } = new List<LogroUsuario>();
        public ICollection<TemaUsuario> TemasUsuarios { get; set; } = new List<TemaUsuario>();
    }
}