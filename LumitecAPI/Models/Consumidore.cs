using System;
using System.Collections.Generic;

namespace LumitecAPI.Models;

public partial class Consumidore
{
    public int IdConsumidor { get; set; }

    public string NombreConsumidor { get; set; } = null!;

    public int? Id_Role { get; set; }

    public virtual ICollection<Abono> Abonos { get; set; } = new List<Abono>();

    public virtual ConsuElectricista? Id_RoleNavigation { get; set; }

    public virtual ICollection<ListaNegra> ListaNegraIdCompradorNavigations { get; set; } = new List<ListaNegra>();

    public virtual ICollection<ListaNegra> ListaNegraIdConsumidorNavigations { get; set; } = new List<ListaNegra>();

    public virtual ICollection<SalesClientResume> SalesClientResumes { get; set; } = new List<SalesClientResume>();
}
