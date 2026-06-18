using System;
using System.Collections.Generic;

namespace LumitecAPI.Models;

public partial class Abono
{
    public int id { get; set; }

    public int Factura_Deuda { get; set; }

    public int ID_Usuario { get; set; }

    public decimal Abono_deuda { get; set; }

    public DateTime Fecha_Abono { get; set; }

    public virtual ListaNegra Factura_DeudaNavigation { get; set; } = null!;

    public virtual Consumidore ID_UsuarioNavigation { get; set; } = null!;
}
