using System;
using System.Collections.Generic;

namespace NeoAPI.DTOs.Crp;

public partial class EmpresaDTO
{
    public int IdEmpresa { get; set; }

    public string Nombre { get; set; } = null!;

    public string Descripción { get; set; } = null!;

    public bool Estado { get; set; }

    public DateTime FechaCrea { get; set; }
}
