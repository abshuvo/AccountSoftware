using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace AccountSoftware.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Display(Name = "Category")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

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

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        // New field for storing image filename
        public string? ImagePath { get; set; }
    }
}
