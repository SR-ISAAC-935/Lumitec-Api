using System;
using System.Collections.Generic;

namespace LumitecAPI.Models;

public partial class DetailSalesClient
{
    public int ID_Sale { get; set; }

    public int ID_Venta { get; set; }

    public int ID_Product { get; set; }

    public int Quantity { get; set; }

    public decimal Price { get; set; }

    public DateOnly FechaDetalle { get; set; }

    public virtual Product ID_ProductNavigation { get; set; } = null!;

    public virtual SalesClientResume ID_VentaNavigation { get; set; } = null!;
}
