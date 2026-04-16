using VShop.ProductApi.DTOs;

namespace VShop.ProductApi.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetProducts();
        Task<ProductDto> GetProductById(int id);

        Task AddProduct(ProductDto product);
        Task UpdateProduct(ProductDto product);
        Task DeleteProduct(int id);
    }
}
