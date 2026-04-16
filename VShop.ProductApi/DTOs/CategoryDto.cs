using System.ComponentModel.DataAnnotations;
using VShop.ProductApi.Models;

namespace VShop.ProductApi.DTOs
{
    public class CategoryDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="Name's required!")]
        [MinLength(3,ErrorMessage ="Name's too short")]
        [MaxLength(100, ErrorMessage ="Name's too long")]
        public string? Name { get; set; }

        public ICollection<Product>? Products { get; set; }
    }
}
