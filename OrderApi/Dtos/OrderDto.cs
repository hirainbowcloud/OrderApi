namespace OrderApi.Dtos
{
    public class OrderDto
    {
        public int ErrorStatus { get; set; }
        public string ErrorMessage { get; set; }
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }

        /// <summary>
        /// 0:待付款;1:已付款
        /// </summary>
        public byte Status { get; set; }

        /// <summary>
        /// 0:現金;1:信用卡
        /// </summary>
        public byte PaymentMethod { get; set; }

        public List<OrderDetailDto> Detail {  get; set; }

        public class OrderDetailDto
        {
            public int OrderId { get; set; }

            public int ProductId { get; set; }

            public string ProductName { get; set; }

            public int Quantity { get; set; }

            public decimal UnitPrice { get; set; }
        }
    }
}
