using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Npgsql;
using portfolio.Data;
using portfolio.Models;

namespace portfolio.Controllers;

[Route("Editor/Projects")]
public class EditorProjectsController : Controller
{
    // Regex #3: each image URL, checked line by line
    private static readonly Regex ImageUrlRegex =
        new(@"^https?://\S+\.(jpg|jpeg|png|gif|webp)(\?\S*)?$", RegexOptions.IgnoreCase);

    private readonly ProjectRepository _projects;
    private readonly CourseRepository _courses;

    public EditorProjectsController(ProjectRepository projects, CourseRepository courses)
    {
        _projects = projects;
        _courses = courses;
    }

    private async Task LoadCoursesAsync(int? selected = null)
    {
        ViewBag.Courses = new SelectList(await _courses.GetAllAsync(), "CourseId", "Code", selected);
    }

    // Split the textarea into lines and check each one with Regex.IsMatch.
    // Returns the cleaned list of URLs; adds an error to ModelState for each bad line.
    private List<string> ReadImageUrls(string? text)
    {
        var urls = new List<string>();
        var lines = (text ?? "").Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            if (line.Length == 0) continue;
            if (!ImageUrlRegex.IsMatch(line))
                ModelState.AddModelError("ImageUrlsText",
                    $"Line {i + 1} is not a valid image URL (it must start with http:// or https:// and end in .jpg, .png, .gif or .webp).");
            else
                urls.Add(line);
        }
        return urls;
    }

    private static Project ToProject(ProjectFormViewModel vm) => new()
    {
        ProjectId = vm.ProjectId,
        CourseId = vm.CourseId,
        Title = vm.Title.Trim(),
        Description = string.IsNullOrWhiteSpace(vm.Description) ? null : vm.Description.Trim(),
        VideoUrl = string.IsNullOrWhiteSpace(vm.VideoUrl) ? null : vm.VideoUrl.Trim(),
        DateCompleted = vm.DateCompleted
    };

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        return View(await _projects.GetAllAsync());
    }

    [HttpGet("Create")]
    public async Task<IActionResult> Create()
    {
        await LoadCoursesAsync();
        return View("Form", new ProjectFormViewModel());
    }

    [HttpPost("Create")]
    public async Task<IActionResult> Create(ProjectFormViewModel vm)
    {
        var urls = ReadImageUrls(vm.ImageUrlsText);
        if (ModelState.IsValid)
        {
            try
            {
                // ONE transaction: the project and all its images, or nothing.
                await _projects.AddWithImagesAsync(ToProject(vm), urls);
                return RedirectToAction(nameof(Index));
            }
            catch (PostgresException ex)
            {
                ModelState.AddModelError("", DbErrors.Describe(ex));
            }
        }
        await LoadCoursesAsync(vm.CourseId);
        return View("Form", vm);
    }

    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var p = await _projects.GetByIdAsync(id);
        if (p == null) return NotFound();

        var vm = new ProjectFormViewModel
        {
            ProjectId = p.ProjectId,
            CourseId = p.CourseId,
            Title = p.Title,
            Description = p.Description,
            VideoUrl = p.VideoUrl,
            DateCompleted = p.DateCompleted,
            ImageUrlsText = string.Join("\n", p.Images.Select(i => i.ImageUrl))
        };
        await LoadCoursesAsync(p.CourseId);
        return View("Form", vm);
    }

    [HttpPost("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id, ProjectFormViewModel vm)
    {
        if (id != vm.ProjectId) return NotFound();
        if (await _projects.GetByIdAsync(id) == null) return NotFound();

        var urls = ReadImageUrls(vm.ImageUrlsText);
        if (ModelState.IsValid)
        {
            try
            {
                // ONE transaction: update the project and replace its images.
                await _projects.UpdateWithImagesAsync(ToProject(vm), urls);
                return RedirectToAction(nameof(Index));
            }
            catch (PostgresException ex)
            {
                ModelState.AddModelError("", DbErrors.Describe(ex));
            }
        }
        await LoadCoursesAsync(vm.CourseId);
        return View("Form", vm);
    }

    [HttpGet("Delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _projects.GetByIdAsync(id);
        if (p == null) return NotFound();
        return View(p);
    }

    [HttpPost("Delete/{id:int}")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var p = await _projects.GetByIdAsync(id);
        if (p == null) return NotFound();
        try
        {
            await _projects.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            ModelState.AddModelError("", DbErrors.Describe(ex));
            return View("Delete", p);
        }
    }
}