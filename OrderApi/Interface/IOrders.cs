using OrderApi.Dtos;

namespace OrderApi.Interface
{
    public interface IOrders
    {
        public Task<OrderDto> AddOrderAsync(CreateOrderDto created);

        public Task UspCompleteOrderPaymentAsync(int orderId, byte payment);
    }
}
