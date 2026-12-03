using System;
using System.Collections.Generic;

namespace NeoAPI.DTOs.Crp;

public partial class RolCrpDTO
{
    public int Idrol { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool Estado { get; set; }
}
