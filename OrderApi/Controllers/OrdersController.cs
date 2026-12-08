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
        public async Task<IActionResult> AddOrderAsync(CreateOrderDto dto)
        {
            var order = await _orders.AddOrderAsync(dto);
            if(order.ErrorStatus == 1)
            {   
                return BadRequest(order.ErrorMessage);
            }

            return Ok(order);
        }

        [HttpPost("Payment")]
        public async Task<IActionResult> UspCompleteOrderPaymentAsync(PayDto dto)
        {
            try
            {
                await _orders.UspCompleteOrderPaymentAsync(dto.OrderId, dto.PaymentMethod);
                return NoContent(); //204
            }
            catch (SqlException ex) when (ex.Number == 50001) 
            {
                return BadRequest(ex.Message); //找不到該筆訂單，或訂單不是未付款狀態。404
            }
            catch (SqlException ex) when (ex.Number == 50002) 
            {
                return Conflict(ex.Message); //商品庫存不足，無法完成訂單付款。409
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
