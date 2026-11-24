using System.ComponentModel.DataAnnotations;

public class StudentGradeViewModel
{
    public int StudentId { get; set; }

    public string StudentName { get; set; } = string.Empty;

    [Range(0, 20, ErrorMessage = "The grade must be between 0 and 20.")]
    public decimal? Value { get; set; }
}