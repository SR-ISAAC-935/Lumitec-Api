namespace LumitecAPI.Models.DTOS
{
    public class ListaNegraDTO
    {
        public int IdListado { get; set; }

        public int idComprador { get; set; }
        public int IdConsumidor { get; set; }
        public List<ProductSoldDTO> cart { get; set; } = null;
        public decimal Deuda { get; set; }

        public DateTime FechaVenta { get; set; }

        public int? IdEstado { get; set; }
    }
}
