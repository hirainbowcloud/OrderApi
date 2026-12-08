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
               
        [HttpGet("GetAllProduct")]
        public IActionResult GetProduct() 
        {
            return Ok(_productsServers.GetAllProductAsync());
        }


        [HttpGet("GetProductById/{id}")]
        public IActionResult GetById(int id) 
        {
            if(id <= 0)
                return BadRequest();

            var product = _productsServers.GetProductByIdAsync(id);
            if(product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpGet("search")]
        public IActionResult GetByName(string? name) 
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("請輸入搜尋關鍵字");

            var product = _productsServers.GetProductNameAsync(name);
            
            return Ok(product);
        }

        [HttpPost("AddProduct")]
        public IActionResult AddProduct(ProductDto dto)
        { 
            if(dto == null)
                return BadRequest();

            var product = _productsServers.AddProductAsync(dto);

            return Ok(product);
        }

        [HttpDelete("DeleteProduct/{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var product = _productsServers.DeleteProductAsync(id);
            if(product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpPut("UpdateProduct/{id}")]
        public IActionResult UpdateProduct(int id, ProductDto dto) 
        {
            var product = _productsServers.UpdateProductAsync(id, dto);

            if(product == null)
                return NotFound();

            return Ok(product);
        }
    }
}
