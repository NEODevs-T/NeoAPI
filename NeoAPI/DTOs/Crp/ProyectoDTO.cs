using System;
using System.Collections.Generic;
using NeoAPI.Models.Crp;

namespace NeoAPI.DTOs.Crp;

public partial class ProyectoDTO
{
    public int IdProyecto { get; set; }

    public string Nombre { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public double PresupuestoTotal { get; set; }

    public DateTime FechaCrea { get; set; }

    public int Anio { get; set; }

    public bool Estado { get; set; }

    public int IdEmpresa { get; set; }

    public int IdDepartamento { get; set; }

    public virtual Departamento Departamento { get; set; } = null!;
}
