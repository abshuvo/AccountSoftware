namespace AccountSoftware.ViewModels
{
    public class SaleViewModel
    {
        public string? CustomerName { get; set; }
        public decimal Discount { get; set; }
        public string? PaymentMethod { get; set; }
        public List<SaleItemViewModel> SaleItems { get; set; } = new List<SaleItemViewModel>();
        public decimal TotalAmount { get; set; }
        public List<ProductSelection> AvailableProducts { get; set; } = new List<ProductSelection>();
        public int Id { get; internal set; }
    }

    public class ProductSelection
    {
        public int Id { get; set; }
        public string DisplayText { get; set; }
        public decimal SellingPrice { get; set; }
        public int QuantityInStock { get; set; }
    }
}
