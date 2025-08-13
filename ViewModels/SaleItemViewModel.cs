namespace AccountSoftware.ViewModels
{
    public class SaleItemViewModel
    {
        public int Index { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public List<ProductSelection> AvailableProducts { get; set; }
    }
}
