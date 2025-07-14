using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace AccountSoftware.ViewModels
{
    public class ReportFilterModel
    {
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        [Display(Name = "Export As")]
        public string ExportType { get; set; } = "View"; // View, PDF, Excel
    }
}
