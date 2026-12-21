
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeoAPI.DTOs.Crp;
using NeoAPI.Models.Crp;

namespace NeoAPI.Controllers.Crp;

[ApiController]
[Route("api/crp/[controller]")]
public class EmpresaController : ControllerBase
{
    private readonly CrpContext _context;

    public EmpresaController(CrpContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetEmpresas(int? id)
    {
        var query = _context.Empresas
            .Where(x => x.Estado == true);

        if (id.HasValue)
            query = query.Where(x => x.IdEmpresa == id.Value);

        var result = await query
            .Select(x => new EmpresaDTO
            {
                IdEmpresa = x.IdEmpresa,
                Nombre = x.Nombre,
                Descripción = x.Descripción,
                Estado = x.Estado,
                FechaCrea = x.FechaCrea
            })
            .ToListAsync();

        if (!result.Any())
            return NotFound("No hay empresas activas registradas.");

        return Ok(result);
    }
}
