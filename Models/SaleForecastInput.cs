using System.ComponentModel.DataAnnotations.Schema;

namespace AccountSoftware.Models
{
    [NotMapped]
    public class SaleForecastInput
    {
        public float DayOfYear { get; set; }
        public float Year { get; set; }
        public float Quantity { get; set; }
    }
}
