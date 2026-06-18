namespace LumitecAPI.Models.DTOS
{
    public class ProductDTO
    {
        public int ID_Product { get; set; }

        public string Product_Name { get; set; } = null!;

        public string? Product_Provider { get; set; }

        public decimal Product_Prices { get; set; }

        public int Product_Stock { get; set; }

        public decimal? Product_buyed { get; set; }
    }
}
