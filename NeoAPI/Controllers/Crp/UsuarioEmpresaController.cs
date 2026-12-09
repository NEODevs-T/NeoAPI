
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeoAPI.Models.Crp;

namespace NeoAPI.Controllers.Crp;

[ApiController]
[Route("api/crp/[controller]")]
public class UsuarioEmpresaController : ControllerBase
{
    private readonly CrpContext _context;

    public UsuarioEmpresaController(CrpContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsuariosEmpresa(
        int? id,
        int? idUsuario,
        int? idEmpresa,
        int? idDepartamento,
        int? idRol)
    {
        var query = _context.UsuarioEmpresas
            .AsQueryable();

        if (id.HasValue)
            query = query.Where(x => x.IdusuarioEmpresa == id.Value);

        if (idUsuario.HasValue)
            query = query.Where(x => x.Idusuario == idUsuario.Value);

        if (idEmpresa.HasValue)
            query = query.Where(x => x.Idempresa == idEmpresa.Value);

        if (idDepartamento.HasValue)
            query = query.Where(x => x.IdDepartamento == idDepartamento.Value);

        if (idRol.HasValue)
            query = query.Where(x => x.Idrol == idRol.Value);

        var result = await query
            .Select(x => new
            {
                x.IdusuarioEmpresa,

                Usuario = new
                {
                    x.IdusuarioNavigation.Idusuario,
                    x.IdusuarioNavigation.Nombre,
                    x.IdusuarioNavigation.Apellido,
                    x.IdusuarioNavigation.Correo,
                    x.IdusuarioNavigation.Usuario
                },

                Empresa = new
                {
                    x.IdempresaNavigation.IdEmpresa,
                    x.IdempresaNavigation.Nombre
                },

                Departamento = new
                {
                    x.IdDepartamentoNavigation.IdDepartamento,
                    x.IdDepartamentoNavigation.Nombre
                },

                Rol = new
                {
                    x.IdrolNavigation.Idrol,
                    x.IdrolNavigation.Nombre
                }
            })
            .ToListAsync();

        if (!result.Any())
            return NotFound("No hay relaciones de usuarios con empresas registradas.");

        return Ok(result);
    }
}
