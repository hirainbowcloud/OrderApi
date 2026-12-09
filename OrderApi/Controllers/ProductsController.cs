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
        public async Task<IActionResult> GetByIdAsync(int id) 
        {
            if(id <= 0)
                return BadRequest();

            var product = await _productsServers.GetProductByIdAsync(id);
            if(product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpGet("search")]
        public async Task<IActionResult> GetByNameAsync(string? name) 
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("請輸入搜尋關鍵字");

            var product = await _productsServers.GetProductNameAsync(name);
            
            return Ok(product);
        }

        [HttpPost("AddProduct")]
        public async Task<IActionResult> AddProductAsync(ProductDto dto)
        { 
            if(dto == null)
                return BadRequest();

            var product = await _productsServers.AddProductAsync(dto);

            return Ok(product);
        }

        [HttpDelete("DeleteProduct/{id}")]
        public async Task<IActionResult> DeleteProductAsync(int id)
        {
            var product = await _productsServers.DeleteProductAsync(id);
            if(product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpPut("UpdateProduct/{id}")]
        public async Task<IActionResult> UpdateProductAsync(int id, ProductDto dto) 
        {
            var product = await _productsServers.UpdateProductAsync(id, dto);

            if(product == null)
                return NotFound();

            return Ok(product);
        }
    }
}
