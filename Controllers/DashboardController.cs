using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectDash.Services;

namespace ProjectDash.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly IDashboardService _dashboard;

    public DashboardController(IDashboardService dashboard)
    {
        _dashboard = dashboard;
    }

    public async Task<IActionResult> Index()
    {
        var summary = await _dashboard.GetSummaryAsync();
        return View(summary);
    }

    [HttpGet]
    public async Task<IActionResult> ChartData()
    {
        var data = await _dashboard.GetChartDataAsync();
        return Json(data);
    }
}
