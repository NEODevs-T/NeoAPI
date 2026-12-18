
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using NeoAPI.Models.Crp;
using NeoAPI.DTOs.Crp;

namespace NeoAPI.Controllers.Crp;

[ApiController]
[Route("api/crp/[controller]")]
public class UsuarioController : ControllerBase
{
    private readonly CrpContext _context;
    private readonly IConfiguration _configuration;

    public UsuarioController(
        CrpContext context,
        IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsuarios(int? id)
    {
        var query = _context.UsuarioCrps
            .Where(x => x.Estado == true);

        if (id.HasValue)
        {
            query = query.Where(
                x => x.Idusuario == id.Value
            );
        }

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
        {
            return NotFound(
                "No hay usuarios activos registrados."
            );
        }

        return Ok(result);
    }

    [HttpPost("Login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginDTO login)
    {
        if (string.IsNullOrWhiteSpace(login.Usuario) ||
            string.IsNullOrWhiteSpace(login.Contraseña))
        {
            return BadRequest(
                "Debe ingresar el usuario y la contraseña."
            );
        }

        var usuario = await _context.UsuarioCrps
            .FirstOrDefaultAsync(x =>
                x.Usuario == login.Usuario &&
                x.Estado == true);

        if (usuario == null ||
            usuario.Contraseña != login.Contraseña)
        {
            return Unauthorized(
                "Usuario o contraseña incorrectos."
            );
        }

        // CAMBIO 1: Obtener todas las asignaciones activas.
        var asignaciones = await _context.UsuarioEmpresas
            .Include(x => x.IdempresaNavigation)
            .Include(x => x.IdDepartamentoNavigation)
            .Include(x => x.IdrolNavigation)
            .Where(x =>
                x.Idusuario == usuario.Idusuario &&
                x.IdrolNavigation != null &&
                x.IdrolNavigation.Estado)
            .ToListAsync();

        if (!asignaciones.Any())
        {
            return Conflict(
                "El usuario no tiene una empresa, departamento o rol activo asignado."
            );
        }

        var expiracion = DateTime.UtcNow.AddHours(8);

        var token = CrearToken(
            usuario,
            asignaciones,
            expiracion
        );

        // CAMBIO 2: Devolver todas las asignaciones.
        return Ok(new
        {
            mensaje = "Inicio de sesión exitoso.",
            token,
            expiracion,

            usuario = new
            {
                usuario.Idusuario,
                usuario.Nombre,
                usuario.Apellido,
                usuario.Correo,
                usuario.Usuario
            },

            asignaciones = asignaciones.Select(asignacion => new
            {
                asignacion.IdusuarioEmpresa,
                asignacion.Idempresa,
                asignacion.IdDepartamento,
                asignacion.Idrol,
                Rol = asignacion.IdrolNavigation.Nombre
            }).ToList()
        });
    }

    // CAMBIO 3: Recibir una lista de asignaciones.
    private string CrearToken(
        UsuarioCrp usuario,
        List<UsuarioEmpresa> asignaciones,
        DateTime expiracion)
    {
        var claims = new List<Claim>
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                usuario.Idusuario.ToString()
            ),

            new Claim(
                ClaimTypes.Name,
                usuario.Usuario
            ),

            new Claim(
                ClaimTypes.GivenName,
                usuario.Nombre
            ),

            new Claim(
                ClaimTypes.Surname,
                usuario.Apellido
            )
        };

        // Agregar los datos de todas las asignaciones.
        foreach (var asignacion in asignaciones)
        {
            claims.Add(new Claim(
                ClaimTypes.Role,
                asignacion.IdrolNavigation.Nombre
            ));

            claims.Add(new Claim(
                "IdUsuarioEmpresa",
                asignacion.IdusuarioEmpresa.ToString()
            ));

            claims.Add(new Claim(
                "IdEmpresa",
                asignacion.Idempresa.ToString()
            ));

            claims.Add(new Claim(
                "IdDepartamento",
                asignacion.IdDepartamento.ToString()
            ));

            claims.Add(new Claim(
                "IdRol",
                asignacion.Idrol.ToString()
            ));
        }

        // Obtener la clave desde AppSettings:Token
        var key = _configuration
            .GetSection("AppSettings:Token")
            .Value;

        if (string.IsNullOrWhiteSpace(key))
        {
            throw new InvalidOperationException(
                "No se ha configurado AppSettings:Token."
            );
        }

        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(key)
        );

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha512Signature
        );

        var token = new JwtSecurityToken(
            claims: claims,
            expires: expiracion,
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }
}
