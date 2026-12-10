using System.ComponentModel.DataAnnotations;

namespace portfolio.Models;

public class ProjectFormViewModel
{
    public int ProjectId { get; set; }

    [Required(ErrorMessage = "Choose a course.")]
    public int CourseId { get; set; }

    [Required(ErrorMessage = "Enter the project title.")]
    [StringLength(100)]
    public string Title { get; set; } = "";

    [StringLength(2000, ErrorMessage = "Description can be at most 2000 characters.")]
    public string? Description { get; set; }

    // Regex #2: the video link (optional, but if given it must be a YouTube link)
    [StringLength(200)]
    [RegularExpression(@"^(https?://)?(www\.)?(youtube\.com/(watch\?v=|shorts/)|youtu\.be/)[A-Za-z0-9_-]{11}.*$",
        ErrorMessage = "Enter a valid YouTube link.")]
    public string? VideoUrl { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime? DateCompleted { get; set; }

    // One image URL per line
    [Display(Name = "Image URLs (one per line)")]
    public string? ImageUrlsText { get; set; }
}