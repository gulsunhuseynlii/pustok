namespace Pustok.Models
{
    public class Product:Base
    {
        public string Name { get; set; }
        public string Brand { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public decimal DiscountPrice { get; set; }
    }
}
