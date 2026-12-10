namespace portfolio.Models;

public class CourseDetailsViewModel
{
    public Course Course { get; set; } = new();
    public List<Project> Projects { get; set; } = new();
}