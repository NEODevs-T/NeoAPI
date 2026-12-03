using System;
using System.Collections.Generic;
using NeoAPI.Models.Crp;

namespace NeoAPI.DTOs.Crp;

public partial class DepartamentoDTO
{
    public int IdDpto { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool Estado { get; set; }

    public int IdEmpresa { get; set; }

    public virtual Empresa IdEmpresaNavigation { get; set; } = null!;
}
