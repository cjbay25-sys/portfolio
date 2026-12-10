
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using portfolio.Data;
using portfolio.Models;

namespace portfolio.Controllers;

[Authorize]
[Route("Editor/Courses")]
public class EditorCoursesController : Controller
{
    private readonly CourseRepository _courses;

    public EditorCoursesController(CourseRepository courses)
    {
        _courses = courses;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        return View(await _courses.GetAllAsync());
    }

    [HttpGet("Create")]
    public IActionResult Create()
    {
        return View("Form", new Course { Units = 3 });
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Course c)
    {
        if (!ModelState.IsValid)
            return View("Form", c);

        try
        {
            await _courses.AddAsync(c);
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            ModelState.AddModelError("", DbErrors.Describe(ex));
            return View("Form", c);
        }
    }

    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var course = await _courses.GetByIdAsync(id);

        if (course == null)
            return NotFound();

        return View("Form", course);
    }

    [HttpPost("Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Course c)
    {
        if (id != c.CourseId)
            return NotFound();

        if (!ModelState.IsValid)
            return View("Form", c);

        try
        {
            await _courses.UpdateAsync(c);
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            ModelState.AddModelError("", DbErrors.Describe(ex));
            return View("Form", c);
        }
    }

    [HttpGet("Delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var course = await _courses.GetByIdAsync(id);

        if (course == null)
            return NotFound();

        return View(course);
    }

    [HttpPost("Delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var course = await _courses.GetByIdAsync(id);

        if (course == null)
            return NotFound();

        try
        {
            await _courses.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            ModelState.AddModelError("", DbErrors.Describe(ex));
            return View("Delete", course);
        }
    }
}
