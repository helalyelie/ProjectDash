using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectDash.Models.ViewModels;
using ProjectDash.Services;

namespace ProjectDash.Controllers;

[Authorize]
public class ProjectsController : Controller
{
    private readonly IProjectService _projects;

    public ProjectsController(IProjectService projects)
    {
        _projects = projects;
    }

    public IActionResult Index() => View();

    [HttpGet]
    public async Task<IActionResult> List() => Json(await _projects.GetAllAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] ProjectViewModel vm)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var created = await _projects.CreateAsync(vm);
        return Json(created);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update([FromBody] ProjectViewModel vm)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var ok = await _projects.UpdateAsync(vm);
        return ok ? Ok() : NotFound();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _projects.DeleteAsync(id);
        return ok ? Ok() : NotFound();
    }
}
