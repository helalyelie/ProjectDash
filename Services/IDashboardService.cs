using ProjectDash.Models.ViewModels;

namespace ProjectDash.Services;

public interface IDashboardService
{
    Task<DashboardViewModel> GetSummaryAsync();
    Task<ChartDataViewModel> GetChartDataAsync();
}
