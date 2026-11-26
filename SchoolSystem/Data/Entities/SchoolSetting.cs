using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Data.Entities
{
    public class SchoolSetting : IEntity
    {
        public int Id { get; set; }

        [Display(Name = "Maximum Absence Percentage")]
        [Range(0.01, 100, ErrorMessage = "The field {0} must be between 0.01 and 100.")]
        public decimal MaximumAbsencePercentage { get; set; }
    }
}