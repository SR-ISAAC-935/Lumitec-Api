using System;
using System.Collections.Generic;

namespace LumitecAPI.Models;

public partial class Product
{
    public int ID_Product { get; set; }

    public string Product_Name { get; set; } = null!;

    public string? Product_Provider { get; set; }

    public decimal Product_Prices { get; set; }

    public int Product_Stock { get; set; }

    public decimal? Product_buyed { get; set; }

    public virtual ICollection<DetailSalesClient> DetailSalesClients { get; set; } = new List<DetailSalesClient>();

    public virtual ICollection<DetalleListaNegra> DetalleListaNegras { get; set; } = new List<DetalleListaNegra>();
}
