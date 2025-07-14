using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace AccountSoftware.ViewModels
{
    public class PurchaseViewModel
    {
        public int ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(0, double.MaxValue)]
        public decimal BuyingPrice { get; set; }

        public string? Notes { get; set; }

        public SelectList? ProductList { get; set; }
    }
}
