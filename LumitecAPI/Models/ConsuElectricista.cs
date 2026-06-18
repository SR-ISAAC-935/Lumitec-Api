using System;
using System.Collections.Generic;

namespace LumitecAPI.Models;

public partial class ConsuElectricista
{
    public int id { get; set; }

    public string? Descripcion { get; set; }

    public virtual ICollection<Consumidore> Consumidores { get; set; } = new List<Consumidore>();
}
