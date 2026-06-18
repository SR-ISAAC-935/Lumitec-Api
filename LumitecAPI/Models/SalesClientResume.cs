using System;
using System.Collections.Generic;

namespace LumitecAPI.Models;

public partial class SalesClientResume
{
    public int ID_Sales { get; set; }

    public int ID_Usuario { get; set; }

    public decimal Total { get; set; }

    public DateOnly FechaVenta { get; set; }

    public int? ID_Consumidor { get; set; }

    public virtual ICollection<DetailSalesClient> DetailSalesClients { get; set; } = new List<DetailSalesClient>();

    public virtual Consumidore ID_UsuarioNavigation { get; set; } = null!;
}
