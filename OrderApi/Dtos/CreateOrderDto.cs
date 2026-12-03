using OrderApi.Controllers;

namespace OrderApi.Dtos
{
    public class CreateOrderDto
    {
        public int CustomersId { get; set; }

        public List<CreateOrderItemDto> OrderItem { get; set; } = new();

        public class CreateOrderItemDto
        { 
            public int ProductId { get; set; }            
            public int Quantity {  get; set; }
        }
    }
}
