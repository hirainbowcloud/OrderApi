using Microsoft.EntityFrameworkCore;
using OrderApi.Dtos;
using OrderApi.Enums;
using OrderApi.Interface;
using OrderApi.Models;
using static OrderApi.Dtos.OrderDto;

namespace OrderApi.Servers
{
    public class OrderService : IOrders
    {
        private readonly OrderDbContext _db;
        public OrderService(OrderDbContext db)
        { 
         _db = db;
        }

        public async Task<OrderDto> AddOrderAsync(CreateOrderDto dto)
        {
            if (dto == null || dto.OrderItem == null || dto.OrderItem.Count == 0)
            {
                return new OrderDto
                {
                    ErrorStatus = 1,
                    ErrorMessage = "訂單沒有資料"
                };
            }
            else
            {
                bool flag = await _db.Customers.AnyAsync(c => c.Id == dto.CustomersId);
                if (flag)
                {
                    Order o = new Order();
                    decimal total = 0;
                    foreach (var item in dto.OrderItem)
                    {
                        int productId = item.ProductId;
                        var product = await _db.Products.FindAsync(productId);
                        int quantity = item.Quantity;
                        if (quantity < 1)
                        {
                            return new OrderDto
                            {
                                ErrorStatus = 1,
                                ErrorMessage = "數量不可為0"
                            };
                        }
                        if (product == null)
                        {
                            return new OrderDto
                            {
                                ErrorStatus = 1,
                                ErrorMessage = "找不到商品"
                            };
                        }
                        else
                        {
                            decimal unitPrice = product.Price;
                            total += unitPrice * quantity;

                            o.OrderDetails.Add(new OrderDetail
                            {
                                ProductId = productId,
                                Quantity = quantity,
                                UnitPrice = unitPrice
                            });
                        }
                    }
                    o.CustomerId = dto.CustomersId;
                    o.OrderDate = DateTime.Now;
                    o.TotalAmount = total;
                    o.Status = (byte)OrderStatus.Unpaid;
                    _db.Orders.Add(o);
                    await _db.SaveChangesAsync();
                    //var getOrderId = o.Id; //會取得儲存到資料表後的Id
                    return new OrderDto
                    {
                        ErrorStatus = 0,
                        Id = o.Id,
                        OrderDate = o.OrderDate,
                        CustomerId = o.CustomerId,
                        TotalAmount = o.TotalAmount,
                        Status = o.Status,
                        Detail = o.OrderDetails.Select(d => new OrderDetailDto
                        {
                            OrderId = d.OrderId,
                            ProductId = d.ProductId,
                            ProductName = d.Product.Name,
                            Quantity = d.Quantity,
                            UnitPrice = d.UnitPrice
                        }).ToList()
                    };
                }
                else 
                {
                    return new OrderDto
                    {
                        ErrorStatus = 1,
                        ErrorMessage = "找不到客戶資料"
                    };
                }
            }
        }

        public async Task UspCompleteOrderPaymentAsync(int orderId, byte payment)
        {
            await _db.Database.ExecuteSqlInterpolatedAsync(
                $"EXEC usp_CompleteOrderPayment @OrderId={orderId}, @PaymentMethod={payment}");
        }
    }
}
