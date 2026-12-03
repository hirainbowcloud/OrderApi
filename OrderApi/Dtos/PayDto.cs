namespace OrderApi.Dtos
{
    public class PayDto
    {
        public int OrderId { get; set; }
        public byte PaymentMethod { get; set; }
    }
}
