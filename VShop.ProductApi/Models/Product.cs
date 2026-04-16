using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace VShop.ProductApi.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name's required!")]
    [MinLength(3, ErrorMessage = "Name's too short")]
    [MaxLength(100, ErrorMessage = "Name's too long")]
    public string? Name { get; set; }

    [Required(ErrorMessage = "Price's Required!")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Description's required!")]
    [MinLength(15, ErrorMessage = "Description's too short")]
    [MaxLength(250, ErrorMessage = "Description's too long")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Stock's required!")]
    [Range(1, 999)]
    public long stock { get; set; }


    public string? ImageUrl { get; set; }


    public Category? Category { get; set; }

    public int? CategoryId { get; set; }
}
