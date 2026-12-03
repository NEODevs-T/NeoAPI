using System;
using System.Collections.Generic;

namespace NeoAPI.Models.Crp;

public partial class UsuarioCrp
{
    public int Idusuario { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Apellido { get; set; }

    public string? Correo { get; set; }

    public string Usuario { get; set; } = null!;

    public string Contraseña { get; set; } = null!;

    public bool Estado { get; set; }

    public virtual ICollection<UsuarioEmpresa> UsuarioEmpresas { get; set; } = new List<UsuarioEmpresa>();
}
