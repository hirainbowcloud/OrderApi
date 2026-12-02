

using OrderApi.Dtos;

namespace OrderApi.Interface
{
    public interface IProducts
    {
        public List<ProductDto> GetAllProduct();

        ProductDto? GetProductById(int id);

        public List<ProductDto> GetProductName(string Name);

        public ProductDto AddProduct(ProductDto product);

        public ProductDto? DeleteProduct(int id);

        public ProductDto? UpdateProduct(int id, ProductDto dto);
    }
}
