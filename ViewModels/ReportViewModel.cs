namespace AccountSoftware.ViewModels
{
    public class ReportViewModel
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal TotalSales { get; set; }
        public decimal TotalPurchases { get; set; }
        public decimal Profit { get; set; }
        public List<TopSellingItem> SaleItems { get; set; } = new List<TopSellingItem>();
    }
}
