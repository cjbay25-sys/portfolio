using Microsoft.AspNetCore.Mvc;
using portfolio.Data;

namespace portfolio.Controllers;

public class CoursesController : Controller
{
    private readonly CourseRepository _courses;

    public CoursesController(CourseRepository courses)
    {
        _courses = courses;
    }

    public async Task<IActionResult> Index()
    {
        var list = await _courses.GetAllAsync();
        return View(list);
    }
}