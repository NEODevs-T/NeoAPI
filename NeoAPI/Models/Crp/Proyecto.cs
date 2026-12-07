using System;
using System.Collections.Generic;

namespace NeoAPI.Models.Crp;

public partial class Proyecto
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

    public virtual ICollection<PresupueMe> PresupueMes { get; set; } = new List<PresupueMe>();
}
