

using OrderApi.Dtos;

namespace OrderApi.Interface
{
    public interface IProducts
    {
        public Task<List<ProductDto>> GetAllProductAsync();

        public Task<ProductDto?> GetProductByIdAsync(int id);

        public Task<List<ProductDto>> GetProductNameAsync(string Name);

        public Task<ProductDto> AddProductAsync(ProductDto product);

        public Task<ProductDto?> DeleteProductAsync(int id);

        public Task<ProductDto?> UpdateProductAsync(int id, ProductDto dto);
    }
}
