using Microsoft.AspNetCore.Mvc;
using portfolio.Data;
using portfolio.Models;

namespace portfolio.Controllers;

public class CoursesController : Controller
{
    private readonly CourseRepository _courses;
    private readonly ProjectRepository _projects;

    public CoursesController(CourseRepository courses, ProjectRepository projects)
    {
        _courses = courses;
        _projects = projects;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _courses.GetAllAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var course = await _courses.GetByIdAsync(id);
        if (course == null) return NotFound();

        var vm = new CourseDetailsViewModel
        {
            Course = course,
            Projects = await _projects.GetByCourseAsync(id)
        };
        return View(vm);
    }
}