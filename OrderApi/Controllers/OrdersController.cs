using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using OrderApi.Dtos;
using OrderApi.Interface;


namespace OrderApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrders _orders;
        public OrdersController(IOrders orders)
        {
            _orders = orders;
        }
        [HttpPost("AddOrder")]
        public IActionResult AddOrder(CreateOrderDto dto)
        {
            var order = _orders.AddOrder(dto);
            if(order.ErrorStatus == 1)
            {
                return BadRequest(order.ErrorMessage);
            }

            return Ok(order);
        }

        [HttpPost("Payment")]
        public IActionResult UspCompleteOrderPayment(PayDto dto)
        {
            try
            {
                _orders.UspCompleteOrderPayment(dto.OrderId, dto.PaymentMethod);
                return Ok();
            }
            catch (SqlException ex) when (ex.Number == 50001) 
            {
                return BadRequest(ex.Message); //找不到該筆訂單，或訂單不是未付款狀態。
            }
            catch (SqlException ex) when (ex.Number == 50002) 
            {
                return BadRequest(ex.Message); //商品庫存不足，無法完成訂單付款
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
