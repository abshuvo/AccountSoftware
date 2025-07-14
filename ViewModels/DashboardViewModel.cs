using AccountSoftware.Models;

namespace AccountSoftware.ViewModels
{
    public class DashboardViewModel
    {
        public decimal TodaysSales { get; set; }
        public decimal TotalProfit { get; set; }
        public List<Product> LowStockProducts { get; set; } = new List<Product>();
    }
}
