namespace ShopApp.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }  = string.Empty;
        public int Count { get; set; }
        public decimal Price { get; set; }
        public required Category Category { get; set; }
    }
}
