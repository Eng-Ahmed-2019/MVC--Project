using System.ComponentModel.DataAnnotations;

namespace MVCProject.ViewModels
{
    public class CreateProductViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;

        [Range(1, 1000000)]
        public decimal Price { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(0, 100000)]
        public int StockQuantity { get; set; }
    }
}