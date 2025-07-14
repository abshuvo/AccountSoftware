namespace AccountSoftware.Models
{
    public class Sale
    {
        public int Id { get; set; }
        public string? CustomerName { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Discount { get; set; }
        public DateTime SaleDate { get; set; } = DateTime.Now;
        public string? PaymentMethod { get; set; }
        public List<SaleItem> SaleItems { get; set; } = new();
    }
}
