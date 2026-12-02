using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
        [HttpPost]
        public IActionResult AddOrder(CreateOrderDto dto)
        {
            var order = _orders.AddOrder(dto);
            if(order.ErrorStatus == 1)
            {
                return BadRequest(order.ErrorMessage);
            }

            return Ok(order);
        }
    }
}
