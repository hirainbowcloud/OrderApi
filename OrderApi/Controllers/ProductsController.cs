using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderApi.Dtos;
using OrderApi.Interface;


namespace OrderApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProducts _productsServers;
        public ProductsController(IProducts products) 
        {
            _productsServers = products;
        }

        [HttpGet]
        public IActionResult GetProduct() 
        {
            return Ok(_productsServers.GetAllProduct());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id) 
        {
            if(id <= 0)
                return BadRequest();

            var product = _productsServers.GetProductById(id);
            if(product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpGet("search")]
        public IActionResult GetByName(string? name) 
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("請輸入搜尋關鍵字");

            var product = _productsServers.GetProductName(name);
            
            return Ok(product);
        }

        [HttpPost]
        public IActionResult AddProduct(ProductDto dto)
        { 
            if(dto == null)
                return BadRequest();

            var product = _productsServers.AddProduct(dto);

            return Ok(product);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var product = _productsServers.DeleteProduct(id);
            if(product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, ProductDto dto) 
        {
            var product = _productsServers.UpdateProduct(id, dto);

            if(product == null)
                return NotFound();

            return Ok(product);
        }
    }
}
