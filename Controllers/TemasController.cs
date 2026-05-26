using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectAether3D.Data;
using ProjectAether3D.Models.Entities;
using ProjectAether3D.Models.Responses;


namespace ProjectAether3D.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TemasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TemasController(AppDbContext context)
        {
            _context = context;
        }

        // GET api/temas
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<Tema>>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var temas = await _context.Temas.ToListAsync();
            return Ok(ApiResponse<List<Tema>>.Ok(temas, "Temas obtenidos correctamente"));
        }

        // GET api/temas/{id}
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<Tema>), 200)]
        [ProducesResponseType(typeof(ApiResponse<Tema>), 404)]
        public async Task<IActionResult> GetById(int id)
        {
            var tema = await _context.Temas.FindAsync(id);
            if (tema == null)
                return NotFound(ApiResponse<Tema>.Fail("Tema no encontrado"));

            return Ok(ApiResponse<Tema>.Ok(tema));
        }

        // GET api/temas/usuario/{usuarioId}
        [HttpGet("usuario/{usuarioId}")]
        [ProducesResponseType(typeof(ApiResponse<List<Tema>>), 200)]
        public async Task<IActionResult> GetByUsuario(int usuarioId)
        {
            var temas = await _context.TemasUsuarios
                .Where(tu => tu.UsuarioId == usuarioId)
                .Include(tu => tu.Tema)
                .Select(tu => tu.Tema!)
                .ToListAsync();

            return Ok(ApiResponse<List<Tema>>.Ok(temas, $"Temas del usuario {usuarioId}"));
        }

        // POST api/temas/desbloquear
        [HttpPost("desbloquear")]
        [ProducesResponseType(typeof(ApiResponse<TemaUsuario>), 200)]
        [ProducesResponseType(typeof(ApiResponse<TemaUsuario>), 400)]
        public async Task<IActionResult> Desbloquear([FromBody] TemaUsuario request)
        {
            var yaDesbloqueado = await _context.TemasUsuarios
                .AnyAsync(tu => tu.UsuarioId == request.UsuarioId && tu.TemaId == request.TemaId);

            if (yaDesbloqueado)
                return BadRequest(ApiResponse<TemaUsuario>.Fail("El tema ya fue desbloqueado"));

            request.FechaDesbloqueo = DateTime.UtcNow;
            _context.TemasUsuarios.Add(request);
            await _context.SaveChangesAsync();

            return Ok(ApiResponse<TemaUsuario>.Ok(request, "Tema desbloqueado correctamente"));
        }
    }
}