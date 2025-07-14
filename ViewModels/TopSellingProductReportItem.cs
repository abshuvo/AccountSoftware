namespace AccountSoftware.ViewModels
{
    public class TopSellingProductReportItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public int QuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal Profit { get; set; }
    }
}
