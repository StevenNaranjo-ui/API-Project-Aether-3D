using Microsoft.EntityFrameworkCore;
using ProjectAether3D.Models.Entities;

namespace ProjectAether3D.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Nivel> Niveles { get; set; }
        public DbSet<PartidaGuardada> Partidas { get; set; }
        public DbSet<ProgresoNivel> Progresos { get; set; }
        public DbSet<IntentoDesafio> Intentos { get; set; }
        public DbSet<Logro> Logros { get; set; }
        public DbSet<LogroUsuario> LogrosUsuarios { get; set; }
        public DbSet<Tema> Temas { get; set; }
        public DbSet<TemaUsuario> TemasUsuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.NombreUsuario).IsUnique();

            modelBuilder.Entity<PartidaGuardada>()
                .HasOne(p => p.Usuario)
                .WithOne(u => u.Partida)
                .HasForeignKey<PartidaGuardada>(p => p.UsuarioId);

            modelBuilder.Entity<ProgresoNivel>()
                .HasIndex(p => new { p.UsuarioId, p.NivelId }).IsUnique();

            modelBuilder.Entity<IntentoDesafio>()
                .Property(i => i.TipoError)
                .HasConversion<string>();

            // ── Seed Niveles ──────────────────────────────────
            modelBuilder.Entity<Nivel>().HasData(
                new Nivel
                {
                    Id = 1,
                    Numero = 1,
                    Nombre = "La Primera Compuerta",
                    Descripcion = "Completa el if/else para desbloquear la puerta.",
                    TipoDesafio = "Condicional",
                    CodigoSolucion = "if(input==answer){door.Unlock();}"
                },
                new Nivel
                {
                    Id = 2,
                    Numero = 2,
                    Nombre = "Filtro de Datos",
                    Descripcion = "Implementa la validación para filtrar datos corruptos.",
                    TipoDesafio = "Validacion",
                    CodigoSolucion = "if(data!=null&&data.Length>0){isValid=true;}"
                },
                new Nivel
                {
                    Id = 3,
                    Numero = 3,
                    Nombre = "El Bucle Infinito",
                    Descripcion = "Corrige el ciclo mal implementado.",
                    TipoDesafio = "Ciclo",
                    CodigoSolucion = "while(i<10){Process(i);i++;}"
                }
            );

            // ── Seed Logros ───────────────────────────────────
            modelBuilder.Entity<Logro>().HasData(
                new Logro { Id = 1, Nombre = "Primera Compuerta", Descripcion = "Completaste el Módulo 1", Condicion = "nivel_1_completado", IconoUrl = "" },
                new Logro { Id = 2, Nombre = "Filtro Activo", Descripcion = "Completaste el Módulo 2", Condicion = "nivel_2_completado", IconoUrl = "" },
                new Logro { Id = 3, Nombre = "Ciclo Corregido", Descripcion = "Completaste el Módulo 3", Condicion = "nivel_3_completado", IconoUrl = "" },
                new Logro { Id = 4, Nombre = "Protocolo AETHER", Descripcion = "Escapaste del laboratorio", Condicion = "juego_completado", IconoUrl = "" },
                new Logro { Id = 5, Nombre = "Sin Errores", Descripcion = "Nivel completado en el primer intento", Condicion = "nivel_sin_error", IconoUrl = "" }
            );

            // ── Seed Temas ────────────────────────────────────
            modelBuilder.Entity<Tema>().HasData(
                new Tema { Id = 1, Nombre = "Laboratorio Azul", Descripcion = "Tema por defecto", ImagenUrl = "", EsPorDefecto = true },
                new Tema { Id = 2, Nombre = "Modo Emergencia", Descripcion = "Iluminación roja", ImagenUrl = "", EsPorDefecto = false },
                new Tema { Id = 3, Nombre = "Sistema Estabilizado", Descripcion = "Verde — protocolo cerrado", ImagenUrl = "", EsPorDefecto = false }
            );
        }
    }
}