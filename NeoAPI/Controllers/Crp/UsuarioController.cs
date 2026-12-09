
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeoAPI.Models.Crp;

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
}
