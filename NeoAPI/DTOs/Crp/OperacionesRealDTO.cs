using System;
using System.Collections.Generic;
using NeoAPI.Models.Crp;

namespace NeoAPI.DTOs.Crp;

public partial class OperacionesRealDTO
{
    public int IdOperacion { get; set; }

    public int IdPresupuestoMensual { get; set; }

    public double Monto { get; set; }

    public string? Observaciones { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual PresupueMe IdPresupuestoMensualNavigation { get; set; } = null!;
}
