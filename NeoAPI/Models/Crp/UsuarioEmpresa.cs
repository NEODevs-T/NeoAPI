using System;
using System.Collections.Generic;

namespace NeoAPI.Models.Crp;

public partial class UsuarioEmpresa
{
    public int IdusuarioEmpresa { get; set; }

    public int Idusuario { get; set; }

    public int Idempresa { get; set; }

    public int IdDepartamento { get; set; }

    public int Idrol { get; set; }

    public virtual Departamento IdDepartamentoNavigation { get; set; } = null!;

    public virtual Empresa IdempresaNavigation { get; set; } = null!;

    public virtual RolCrp IdrolNavigation { get; set; } = null!;

    public virtual UsuarioCrp IdusuarioNavigation { get; set; } = null!;
}