using System.ComponentModel.DataAnnotations;
using SchoolSystem.Data.Entities;

namespace SchoolSystem.Models
{
    public class ClassViewModel : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "The field {0} is required.")]
        [MaxLength(100, ErrorMessage = "The field {0} only can contain {1} characters length.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "The field {0} is required.")]
        [RegularExpression(@"^\d{4}/\d{4}$", ErrorMessage = "The academic year must have the format YYYY/YYYY.")]
        public string AcademicYear { get; set; }

        [Required(ErrorMessage = "Please select a shift.")]
        public Class.ClassShift? Shift { get; set; }

        [Required(ErrorMessage = "Please select a course.")]
        public int? CourseId { get; set; }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var results = new List<ValidationResult>();

            if (!string.IsNullOrWhiteSpace(AcademicYear))
            {
                var years = AcademicYear.Split('/');

                if (years.Length == 2 &&
                    int.TryParse(years[0], out int firstYear) &&
                    int.TryParse(years[1], out int secondYear) &&
                    secondYear != firstYear + 1)
                {
                    results.Add(new ValidationResult(
                        "The second year must be the year immediately after the first.",
                        new[] { nameof(AcademicYear) }));
                }
            }

            return results;
        }
    }
}