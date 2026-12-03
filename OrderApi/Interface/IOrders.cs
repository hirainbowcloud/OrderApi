using OrderApi.Dtos;

namespace OrderApi.Interface
{
    public interface IOrders
    {
        public OrderDto AddOrder(CreateOrderDto created);

        public void UspCompleteOrderPayment(int orderId, byte payment);
    }
}
