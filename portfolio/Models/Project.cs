namespace portfolio.Models;

public class Project
{
    public int ProjectId { get; set; }
    public int CourseId { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public string? VideoUrl { get; set; }
    public DateTime? DateCompleted { get; set; }

    // Filled in by the repository when needed
    public string? CourseCode { get; set; }
    public List<ProjectImage> Images { get; set; } = new();
}