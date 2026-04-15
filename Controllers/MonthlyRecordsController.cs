using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectDash.Models.ViewModels;
using ProjectDash.Services;

namespace ProjectDash.Controllers;

[Authorize]
public class MonthlyRecordsController : Controller
{
    private readonly IMonthlyRecordService _records;
    private readonly IProjectService _projects;

    public MonthlyRecordsController(IMonthlyRecordService records, IProjectService projects)
    {
        _records = records;
        _projects = projects;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Projects = await _projects.GetAllAsync();
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> List(int? projectId, DateTime? from, DateTime? to) =>
        Json(await _records.GetAsync(projectId, from, to));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] MonthlyRecordViewModel vm)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var created = await _records.CreateAsync(vm);
        return Json(created);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update([FromBody] MonthlyRecordViewModel vm)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var ok = await _records.UpdateAsync(vm);
        return ok ? Ok() : NotFound();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _records.DeleteAsync(id);
        return ok ? Ok() : NotFound();
    }
}
