using System.ComponentModel.DataAnnotations;

namespace MVCProject.Models
{
    public class Product
    {
        public int Id { get; set; }


        public bool isActive { get; set; }



        [Required(ErrorMessage = "Product name is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters")]
        public string Name { get; set; } = string.Empty;



        [Range(1, 1000000, ErrorMessage = "Price must be greater than zero")]
        public decimal Price { get; set; } = decimal.Zero;



        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        public int StockQuantity { get; set; }
    }
}