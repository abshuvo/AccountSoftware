using Microsoft.ML.Data;
using System.ComponentModel.DataAnnotations.Schema;

namespace AccountSoftware.Models
{
    [NotMapped]
    public class SaleForecastOutput
    {
        public float[] ForecastedQuantity { get; set; }
    }
}
