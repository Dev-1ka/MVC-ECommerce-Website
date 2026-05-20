using System.ComponentModel.DataAnnotations;

namespace ECommerce_MVC.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [StringLength(50,
            ErrorMessage = "Maximum 50 characters allowed")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(200,
            ErrorMessage = "Maximum 200 characters allowed")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(1, 1000000,
            ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Stock is required")]
        [Range(0, 1000,
            ErrorMessage = "Stock must be between 0 and 1000")]
        public int Stock { get; set; }

        public bool IsDeleted { get; set; } = false;
    }
}
