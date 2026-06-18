using System;
using System.Collections.Generic;

namespace LumitecAPI.Models;

public partial class Role
{
    public int id { get; set; }

    public string Rol { get; set; } = null!;

    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
