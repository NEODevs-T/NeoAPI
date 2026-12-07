
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeoAPI.DTOs.Crp;
using NeoAPI.Models.Crp;

namespace NeoAPI.Controllers.Crp;

[ApiController]
[Route("api/crp/[controller]")]
public class DepartamentoController : ControllerBase
{
    private readonly CrpContext _context;

    public DepartamentoController(CrpContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetDepartamentos(
        int? id,
        int? idEmpresa)
    {
        var query = _context.Departamentos
            .Where(x => x.Estado == true);

        if (id.HasValue)
            query = query.Where(x => x.IdDepartamento == id.Value);

        if (idEmpresa.HasValue)
            query = query.Where(x => x.IdEmpresa == idEmpresa.Value);

        var result = await query
            .Select(x => new DepartamentoDTO
            {
                IdDepartamento = x.IdDepartamento,
                Nombre = x.Nombre,
                Descripcion = x.Descripcion,
                Estado = x.Estado,
                IdEmpresa = x.IdEmpresa
            })
            .ToListAsync();

        if (!result.Any())
            return NotFound("No hay departamentos activos registrados.");

        return Ok(result);
    }
}
