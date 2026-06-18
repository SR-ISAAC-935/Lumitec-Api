namespace LumitecAPI.Models.DTOS
{
    public class AbonosDTO
    {
        public int id { get; set; }

        public int Factura_Deuda { get; set; }

        public int ID_Usuario { get; set; }

        public decimal Abono_deuda { get; set; }

        public DateTime Fecha_Abono { get; set; }
    }
}
