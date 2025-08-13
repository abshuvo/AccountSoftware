using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Xml.Linq;

namespace AccountSoftware.ViewModels
{
    public class ProductViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Display(Name = "Buying Price")]
        [Range(0, double.MaxValue)]
        public decimal BuyingPrice { get; set; }

        [Display(Name = "Selling Price")]
        [Range(0, double.MaxValue)]
        public decimal SellingPrice { get; set; }

        [Display(Name = "Quantity in Stock")]
        public int QuantityInStock { get; set; }

        [Display(Name = "Minimum Stock Level")]
        public int MinimumStockLevel { get; set; }
        // For file upload
        public IFormFile? ImageFile { get; set; } // For uploading image
        public string? ExistingImagePath { get; set; } // For displaying current image
        public IEnumerable<SelectListItem>? CategoryList { get; set; }
    }
}
