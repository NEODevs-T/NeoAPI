using System;
using System.Collections.Generic;
using NeoAPI.Models.Crp;

namespace NeoAPI.DTOs.Crp;

public partial class PresupueMeDTO
{
    public int IdPresupuestoMensual { get; set; }

    public int IdProyecto { get; set; }

    public byte Mes { get; set; }

    public double MontoPresupuesto { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual Proyecto IdProyectoNavigation { get; set; } = null!;

    public virtual OperacionesReal? OperacionesReal { get; set; }

    public virtual RealFinanza? RealFinanza { get; set; }
}
