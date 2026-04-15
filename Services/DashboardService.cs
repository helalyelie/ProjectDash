using System.Globalization;
using Microsoft.EntityFrameworkCore;
using ProjectDash.Data;
using ProjectDash.Models.ViewModels;

namespace ProjectDash.Services;

public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _db;

    public DashboardService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<DashboardViewModel> GetSummaryAsync()
    {
        var totalProjects = await _db.Projects.CountAsync(p => p.IsActive);
        var totalManHours = await _db.MonthlyRecords.SumAsync(r => (decimal?)r.ManHours) ?? 0m;
        var totalIncidents = await _db.MonthlyRecords.SumAsync(r => (int?)r.Incidents) ?? 0;

        // Standard OSHA-style incident rate: (incidents * 200,000) / manhours
        decimal rate = totalManHours > 0
            ? Math.Round((totalIncidents * 200_000m) / totalManHours, 2)
            : 0m;

        return new DashboardViewModel
        {
            TotalProjects = totalProjects,
            TotalManHours = totalManHours,
            TotalIncidents = totalIncidents,
            IncidentRate = rate
        };
    }

    public async Task<ChartDataViewModel> GetChartDataAsync()
    {
        // Incidents by project (bar)
        var incidentsByProject = await _db.Projects
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .Select(p => new LabelValue
            {
                Label = p.Name,
                Value = p.MonthlyRecords.Sum(r => (decimal?)r.Incidents) ?? 0
            })
            .ToListAsync();

        // Monthly trend — total ManHours per month across all projects (line)
        var monthly = await _db.MonthlyRecords
            .AsNoTracking()
            .GroupBy(r => new { r.RecordDate.Year, r.RecordDate.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Total = g.Sum(x => x.ManHours)
            })
            .OrderBy(x => x.Year).ThenBy(x => x.Month)
            .ToListAsync();

        var trend = monthly
            .Select(m => new LabelValue
            {
                Label = new DateTime(m.Year, m.Month, 1).ToString("MMM yy", CultureInfo.InvariantCulture),
                Value = m.Total
            })
            .ToList();

        // Incident breakdown (doughnut)
        var breakdown = new IncidentBreakdown
        {
            NearMisses = await _db.MonthlyRecords.SumAsync(r => (int?)r.NearMisses) ?? 0,
            FirstAid = await _db.MonthlyRecords.SumAsync(r => (int?)r.FirstAid) ?? 0,
            LostTimeInjuries = await _db.MonthlyRecords.SumAsync(r => (int?)r.LostTimeInjuries) ?? 0
        };

        return new ChartDataViewModel
        {
            IncidentsByProject = incidentsByProject,
            MonthlyManHoursTrend = trend,
            Breakdown = breakdown
        };
    }
}
