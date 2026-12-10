using Microsoft.AspNetCore.Mvc;
using portfolio.Data;

namespace portfolio.Controllers;

public class ProjectsController : Controller
{
    private readonly ProjectRepository _projects;

    public ProjectsController(ProjectRepository projects)
    {
        _projects = projects;
    }

    public async Task<IActionResult> Details(int id)
    {
        var project = await _projects.GetByIdAsync(id);
        if (project == null) return NotFound();
        return View(project);
    }
}