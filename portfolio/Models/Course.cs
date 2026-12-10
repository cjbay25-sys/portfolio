using System.ComponentModel.DataAnnotations;

namespace portfolio.Models;

public class Course
{
    public int CourseId { get; set; }

    [Required(ErrorMessage = "Enter the course code.")]
    [StringLength(15)]
    [RegularExpression(@"^[A-Z]{2,10}[0-9]{0,3}$",
        ErrorMessage = "Use capital letters followed by up to 3 digits, e.g. DBMWEB1.")]
    public string Code { get; set; } = "";

    [Required(ErrorMessage = "Enter the course title.")]
    [StringLength(100)]
    public string Title { get; set; } = "";

    [Range(1, 6, ErrorMessage = "Units must be from 1 to 6.")]
    public int Units { get; set; }
}