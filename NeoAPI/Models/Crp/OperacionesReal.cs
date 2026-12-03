using System;
using System.Collections.Generic;

namespace NeoAPI.Models.Crp;

public partial class OperacionesReal
{
    public int IdOperacion { get; set; }

    public int IdPresupuestoMensual { get; set; }

    public double Monto { get; set; }

    public string? Observaciones { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual PresupueMe IdPresupuestoMensualNavigation { get; set; } = null!;
}
