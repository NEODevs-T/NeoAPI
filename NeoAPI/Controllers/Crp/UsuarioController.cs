using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeoAPI.Models.Crp;
using NeoAPI.DTOs.Crp;

namespace NeoAPI.Controllers.Crp;

[ApiController]
[Route("api/crp/[controller]")]
public class UsuarioController : ControllerBase
{
    private readonly CrpContext _context;

    public UsuarioController(CrpContext context)
    {
        _context = context;
    }

    // GET: api/crp/Usuario
    // GET: api/crp/Usuario?id=1
    [HttpGet]
    public async Task<IActionResult> GetUsuarios(int? id)
    {
        var query = _context.UsuarioCrps
            .Where(x => x.Estado == true);

        if (id.HasValue)
            query = query.Where(x => x.Idusuario == id.Value);

        var result = await query
            .Select(x => new
            {
                x.Idusuario,
                x.Nombre,
                x.Apellido,
                x.Correo,
                x.Usuario,
                x.Estado
            })
            .ToListAsync();

        if (!result.Any())
            return NotFound("No hay usuarios activos registrados.");

        return Ok(result);
    }

    // POST: api/crp/Usuario/Login
    [HttpPost("Login")]
    public async Task<IActionResult> Login([FromBody] LoginDTO login)
    {
        if (string.IsNullOrWhiteSpace(login.Usuario) ||
            string.IsNullOrWhiteSpace(login.Contraseña))
        {
            return BadRequest("Debe ingresar el usuario y la contraseña.");
        }

        var usuario = await _context.UsuarioCrps
            .FirstOrDefaultAsync(x =>
                x.Usuario == login.Usuario &&
                x.Estado == true);

        if (usuario == null || usuario.Contraseña != login.Contraseña)
        {
            return Unauthorized("Usuario o contraseña incorrectos.");
        }

        var asignaciones = await _context.UsuarioEmpresas
            .Where(x => x.Idusuario == usuario.Idusuario)
            .Select(x => new
            {
                x.IdusuarioEmpresa,
                x.Idempresa,
                x.IdDepartamento,
                x.Idrol
            })
            .ToListAsync();

        if (!asignaciones.Any())
        {
            return Conflict(
                "El usuario no tiene una empresa o departamento asignado."
            );
        }

        return Ok(new
        {
            mensaje = "Inicio de sesión exitoso.",

            usuario = new
            {
                usuario.Idusuario,
                usuario.Nombre,
                usuario.Apellido,
                usuario.Correo,
                usuario.Usuario
            },

            asignaciones
        });
    }
}