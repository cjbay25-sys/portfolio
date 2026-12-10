namespace portfolio.Models;

public class Course
{
    public int CourseId { get; set; }
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public int Units { get; set; }
}