using OrderApi.Models;

namespace OrderApi.Dtos
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = String.Empty;
        public decimal Price { get; set; }
        public int Stock {  get; set; }

        public Product ToEntity() 
        {
            Product pro = new Product()
            { 
             Name = this.Name,
             Price = this.Price,
             Stock = this.Stock,
            };
            return pro;
        }

        public static ProductDto ToDto(Product entity) 
        {
            return new ProductDto()
            {
               Id = entity.Id,
               Name = entity.Name,
               Price = entity.Price,
               Stock = entity.Stock
            };
        }
    }
}
