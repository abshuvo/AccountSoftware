namespace AccountSoftware.Models
{
    public class Purchase
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public int Quantity { get; set; }
        public decimal BuyingPrice { get; set; }
        public DateTime PurchaseDate { get; set; } = DateTime.Now;
        public string? Notes { get; set; }
    }
}
