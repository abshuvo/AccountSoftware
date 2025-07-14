namespace AccountSoftware.ViewModels
{
    public class MonthlySalesReportItem
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public int SalesCount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalProfit { get; set; }
    }
}
