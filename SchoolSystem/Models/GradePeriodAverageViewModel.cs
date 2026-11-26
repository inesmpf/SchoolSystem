using SchoolSystem.Data.Entities;

namespace SchoolSystem.Models
{
    public class GradePeriodAverageViewModel
    {
        public SchoolTerm Term { get; set; }

        public decimal Average { get; set; }
    }
}