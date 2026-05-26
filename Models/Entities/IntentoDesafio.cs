namespace ProjectAether3D.Models.Entities
{
    public enum TipoError
    {
        Ninguno,
        Sintaxis,
        Logica,
        Ciclo
    }

    public class IntentoDesafio
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int NivelId { get; set; }
        public string CodigoIngresado { get; set; } = string.Empty;
        public TipoError TipoError { get; set; } = TipoError.Ninguno;
        public bool Exitoso { get; set; } = false;
        public DateTime FechaIntento { get; set; } = DateTime.UtcNow;

        public Usuario? Usuario { get; set; }
        public Nivel? Nivel { get; set; }
    }
}