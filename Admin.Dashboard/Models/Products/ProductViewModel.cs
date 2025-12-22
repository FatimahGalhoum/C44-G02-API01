using E_Commerce.Domain.Entities.ProductModule;
using System.ComponentModel.DataAnnotations;

namespace Admin.Dashboard.Models.Products
{
    public class ProductViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is Required")]
        public string Name { get; set; } = default!;
        [Required(ErrorMessage = "Description is Required")]
        public string Description { get; set; } = default!;
        public IFormFile? Image { get; set; }
        public string? PictureUrl { get; set; } 
        [Required(ErrorMessage = "Price is Required")]
        [Range(0.1, 100000)]
        public decimal Price { get; set; }
        [Required(ErrorMessage = "Type Id is Required")]
        public int TypeId { get; set; }
        public ProductType? Type { get; set; }
        [Required(ErrorMessage = "Brand Id is Required")]
        public int BrandId { get; set; }
        public ProductBrand? Brand { get; set; }
    }
}
