using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Data.Entities
{
    public enum SchoolTerm
    {
        [Display(Name = "First Term")]
        FirstTerm = 1,

        [Display(Name = "Second Term")]
        SecondTerm = 2,

        [Display(Name = "Third Term")]
        ThirdTerm = 3
    }
}