using System;
using System.Collections.Generic;

namespace NeoAPI.Models.Crp;

public partial class Departamento
{
    public int IdDepartamento { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int IdEmpresa { get; set; }

    public bool Estado { get; set; }

    public virtual ICollection<UsuarioEmpresa> UsuarioEmpresas { get; set; } = new List<UsuarioEmpresa>();

    public virtual ICollection<Proyecto> Proyectos { get; set; } = new List<Proyecto>();
}