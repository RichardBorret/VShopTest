using VShop.ProductApi.DTOs;

namespace VShop.ProductApi.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetCategories();
        Task<IEnumerable<CategoryDto>> GetCategoriesProducts();

        Task<CategoryDto> GetCategoryById(int id);

        Task AddCategory(CategoryDto categoryDto);
        Task DeleteCategory(int id);
        Task UpdateCategory(CategoryDto categoryDto);
    }
}
