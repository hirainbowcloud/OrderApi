using Microsoft.EntityFrameworkCore;
using OrderApi.Dtos;
using OrderApi.Interface;
using OrderApi.Models;

namespace OrderApi.Servers
{
    public class ProductService : IProducts
    {
        private readonly OrderDbContext _db;

        public ProductService(OrderDbContext db)
        { 
            _db = db;
        }       

        public async Task<List<ProductDto>> GetAllProductAsync()
        {
            return await _db.Products.Select( p => ProductDto.ToDto(p)).ToListAsync();
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var findProduct = await _db.Products.FindAsync(id);
            return findProduct == null? null : ProductDto.ToDto(findProduct);

        }

        public async Task<List<ProductDto>> GetProductNameAsync(string name)
        {
            var findProductName = await _db.Products
                .Where(p=> p.Name.Contains(name))
                .OrderBy(p => p.Price)
                .Select(p => ProductDto.ToDto(p))               
                .ToListAsync();
            return findProductName;
        }

        public async Task<ProductDto> AddProductAsync(ProductDto dto)
        {          
            var entity = dto.ToEntity();
            _db.Products.Add(entity);
            await _db.SaveChangesAsync();
            return ProductDto.ToDto(entity);
        }

        public async Task<ProductDto?> DeleteProductAsync(int id) //測試用，訂單有該產品時不會真的刪除產品
        { 
            var product = await _db.Products.FindAsync(id);
            if (product != null)
            {
                _db.Products.Remove(product);
                _db.SaveChangesAsync();

                return ProductDto.ToDto(product);
            }
            else
            {
                return null;
            }            
        }

        public async Task<ProductDto?> UpdateProductAsync(int id, ProductDto dto)
        {
            var product = await _db.Products.FindAsync(id);
            if (product != null) 
            {
                product.Price = dto.Price;
                product.Name = dto.Name;
                product.Stock = dto.Stock;
                _db.SaveChanges();
                return ProductDto.ToDto(product);
            }
            else
            { 
                return null; 
            }
        }
    }
}
