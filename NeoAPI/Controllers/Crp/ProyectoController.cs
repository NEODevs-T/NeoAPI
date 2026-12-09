using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeoAPI.DTOs.Crp;
using NeoAPI.Models.Crp;

namespace NeoAPI.Controllers.Crp;

[ApiController]
[Route("api/crp/[controller]")]
public class ProyectoController : ControllerBase
{
    private readonly CrpContext _context;

    public ProyectoController(CrpContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetProyectos(
        int? id,
        int? idEmpresa,
        int? idDepartamento,
        int? anio)
    {
        var query = _context.Proyectos
            .Where(x => x.Estado == true);

        if (id.HasValue)
            query = query.Where(x => x.IdProyecto == id.Value);

        if (idEmpresa.HasValue)
            query = query.Where(x => x.IdEmpresa == idEmpresa.Value);

        if (idDepartamento.HasValue)
            query = query.Where(x => x.IdDepartamento == idDepartamento.Value);

        if (anio.HasValue)
            query = query.Where(x => x.Anio == anio.Value);

        var result = await query
            .Select(x => new ProyectoDTO
            {
                IdProyecto = x.IdProyecto,
                Nombre = x.Nombre,
                Descripcion = x.Descripcion,
                PresupuestoTotal = x.PresupuestoTotal,
                FechaCrea = x.FechaCrea,
                Anio = x.Anio,
                Estado = x.Estado,
                IdEmpresa = x.IdEmpresa,
                IdDepartamento = x.IdDepartamento
            })
            .ToListAsync();

        if (!result.Any())
            return NotFound("No hay proyectos activos registrados.");

        return Ok(result);
    }
    
    
    [HttpPost]
    public async Task<IActionResult> CrearProyecto(ProyectoDTO model)
    {
        if (string.IsNullOrWhiteSpace(model.Nombre))
            return BadRequest("El nombre del proyecto es obligatorio.");

        if (string.IsNullOrWhiteSpace(model.Descripcion))
            return BadRequest("La descripción del proyecto es obligatoria.");

        if (model.PresupuestoTotal <= 0)
            return BadRequest("El presupuesto total debe ser mayor que cero.");

        if (model.Anio <= 0)
            return BadRequest("Debe indicar un año válido.");

        if (model.IdEmpresa <= 0 || model.IdDepartamento <= 0)
            return BadRequest("Debe indicar una empresa y un departamento válidos.");

        var departamento = await _context.Departamentos
            .FirstOrDefaultAsync(x =>
                x.IdDepartamento == model.IdDepartamento &&
                x.IdEmpresa == model.IdEmpresa &&
                x.Estado == true);

        if (departamento == null)
            return BadRequest("El departamento no existe, está inactivo o no pertenece a la empresa indicada.");

        // Convertir el presupuesto a céntimos para evitar errores de precisión.
        decimal presupuestoTotal = Math.Round(
            Convert.ToDecimal(model.PresupuestoTotal), 2);

        long presupuestoCentimos = (long)(presupuestoTotal * 100);

        // Distribuir el presupuesto entre los 12 meses.
        long centimosPorMes = presupuestoCentimos / 12;
        long centimosRestantes = presupuestoCentimos % 12;

        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var proyecto = new Proyecto
            {
                Nombre = model.Nombre.Trim(),
                Descripcion = model.Descripcion.Trim(),
                PresupuestoTotal = (double)presupuestoTotal,
                FechaCrea = DateTime.Now,
                Anio = model.Anio,
                Estado = true,
                IdEmpresa = model.IdEmpresa,
                IdDepartamento = model.IdDepartamento
            };

            _context.Proyectos.Add(proyecto);

            await _context.SaveChangesAsync();

            for (byte mes = 1; mes <= 12; mes++)
            {
                long centimosMes = centimosPorMes;

                if (mes <= centimosRestantes)
                    centimosMes++;

                decimal montoMes = centimosMes / 100m;

                var presupuesto = new PresupueMe
                {
                    IdProyecto = proyecto.IdProyecto,
                    Mes = mes,
                    MontoPresupuesto = (double)montoMes,
                    FechaCreacion = DateTime.Now
                };

                _context.PresupueMes.Add(presupuesto);
            }

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return Ok(new
            {
                Mensaje = "Proyecto registrado correctamente.",
                Proyecto = new
                {
                    proyecto.IdProyecto,
                    proyecto.Nombre,
                    proyecto.Descripcion,
                    proyecto.PresupuestoTotal,
                    proyecto.FechaCrea,
                    proyecto.Anio,
                    proyecto.Estado,
                    proyecto.IdEmpresa,
                    proyecto.IdDepartamento
                },
                PresupuestoMensualBase = centimosPorMes / 100m,
                MesesGenerados = 12,
                CentimosDistribuidos = centimosRestantes
            });
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();

            return StatusCode(500,
                "Ocurrió un error al registrar el proyecto.");
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarProyecto(int id, ProyectoDTO model)
    {
        if (string.IsNullOrWhiteSpace(model.Nombre))
            return BadRequest("El nombre del proyecto es obligatorio.");

        if (string.IsNullOrWhiteSpace(model.Descripcion))
            return BadRequest("La descripción del proyecto es obligatoria.");

        if (double.IsNaN(model.PresupuestoTotal) ||
            double.IsInfinity(model.PresupuestoTotal) ||
            model.PresupuestoTotal <= 0)
            return BadRequest("El presupuesto total debe ser mayor que cero y válido.");

        if (model.Anio <= 0)
            return BadRequest("Debe indicar un año válido.");

        if (model.IdEmpresa <= 0 || model.IdDepartamento <= 0)
            return BadRequest("Debe indicar una empresa y un departamento válidos.");

        var proyecto = await _context.Proyectos
            .Include(x => x.PresupueMes)
            .FirstOrDefaultAsync(x => x.IdProyecto == id && x.Estado == true);

        if (proyecto == null)
            return NotFound("El proyecto no existe o está inactivo.");

        var departamento = await _context.Departamentos
            .FirstOrDefaultAsync(x =>
                x.IdDepartamento == model.IdDepartamento &&
                x.IdEmpresa == model.IdEmpresa &&
                x.Estado == true);

        if (departamento == null)
            return BadRequest("El departamento no existe, está inactivo o no pertenece a la empresa indicada.");

        // Validar que existan los 12 presupuestos mensuales.
        var presupuestosMensuales = proyecto.PresupueMes
            .OrderBy(x => x.Mes)
            .ToList();

        if (presupuestosMensuales.Count != 12 ||
            !presupuestosMensuales.Select(x => x.Mes)
                .SequenceEqual(Enumerable.Range(1, 12).Select(x => (byte)x)))
        {
            return BadRequest("El proyecto no tiene sus 12 presupuestos mensuales correctamente registrados.");
        }

        // Convertir el presupuesto total a céntimos.
        decimal presupuestoTotal = Math.Round(
            Convert.ToDecimal(model.PresupuestoTotal), 2);

        long presupuestoCentimos = (long)(presupuestoTotal * 100m);

        // Distribuir el presupuesto entre los 12 meses.
        long centimosPorMes = presupuestoCentimos / 12;
        long centimosRestantes = presupuestoCentimos % 12;

        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // Actualizar los datos del proyecto.
            proyecto.Nombre = model.Nombre.Trim();
            proyecto.Descripcion = model.Descripcion.Trim();
            proyecto.PresupuestoTotal = (double)presupuestoTotal;
            proyecto.Anio = model.Anio;
            proyecto.IdEmpresa = model.IdEmpresa;
            proyecto.IdDepartamento = model.IdDepartamento;

            DateTime fechaActualizacion = DateTime.Now;

            // Actualizar los 12 presupuestos sin cambiar sus identificadores.
            foreach (var presupuesto in presupuestosMensuales)
            {
                long centimosMes = centimosPorMes;

                if (presupuesto.Mes <= centimosRestantes)
                    centimosMes++;

                decimal montoMes = centimosMes / 100m;

                presupuesto.MontoPresupuesto = (double)montoMes;
                presupuesto.FechaActualizacion = fechaActualizacion;
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(new
            {
                Mensaje = "Proyecto actualizado correctamente.",
                Proyecto = new
                {
                    proyecto.IdProyecto,
                    proyecto.Nombre,
                    proyecto.Descripcion,
                    proyecto.PresupuestoTotal,
                    proyecto.FechaCrea,
                    proyecto.Anio,
                    proyecto.Estado,
                    proyecto.IdEmpresa,
                    proyecto.IdDepartamento
                },
                PresupuestosMensuales = presupuestosMensuales.Select(x => new
                {
                    x.IdPresupuestoMensual,
                    x.Mes,
                    x.MontoPresupuesto,
                    x.FechaActualizacion
                }),
                MesesActualizados = 12
            });
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            return StatusCode(500, "Ocurrió un error al actualizar el proyecto.");
        }
    }

}