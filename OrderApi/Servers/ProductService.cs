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

        public List<ProductDto> GetAllProduct()
        {
            return _db.Products.Select( p => ProductDto.ToDto(p)).ToList();
        }

        public ProductDto? GetProductById(int id)
        {
            var findProduct = _db.Products.Find(id);
            return findProduct == null? null : ProductDto.ToDto(findProduct);

        }

        public List<ProductDto> GetProductName(string name)
        {
            var findProductName = _db.Products
                .Where(p=> p.Name.Contains(name))
                .OrderBy(p => p.Price)
                .Select(p => ProductDto.ToDto(p))               
                .ToList();
            return findProductName;
        }

        public ProductDto AddProduct(ProductDto dto)
        {          
            var entity = dto.ToEntity();
            _db.Products.Add(entity);
            _db.SaveChanges();
            return ProductDto.ToDto(entity);
        }

        public ProductDto? DeleteProduct(int id) //測試用，訂單有該產品時不會真的刪除產品
        { 
            var product = _db.Products.Find(id);
            if (product != null)
            {
                _db.Products.Remove(product);
                _db.SaveChanges();

                return ProductDto.ToDto(product);
            }
            else
            {
                return null;
            }            
        }

        public ProductDto? UpdateProduct(int id, ProductDto dto)
        {
            var product = _db.Products.Find(id);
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
