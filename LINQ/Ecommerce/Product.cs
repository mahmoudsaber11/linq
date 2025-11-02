namespace ConsoleApp1322
{
    public class Product
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Category { get; set; }
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }

        public ProductDto ToDto()
        {
            return new ProductDto
            {
                Name = this.Name,
                Category = this.Category,
                Price = this.UnitPrice
            };
        }

        public override string ToString()
            => $"Id:{Id}, Name:{Name}, Category:{Category}, UnitPrice:{UnitPrice}, UnitsInStock:{UnitsInStock}";
    }
}

public class ProductDto
{
    public string?  Name { get; set; }
    public string? Category { get; set; }
    public decimal Price { get; set; }
}