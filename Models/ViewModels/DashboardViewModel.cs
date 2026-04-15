namespace ProjectDash.Models.ViewModels;

public class DashboardViewModel
{
    public int TotalProjects { get; set; }
    public decimal TotalManHours { get; set; }
    public int TotalIncidents { get; set; }
    public decimal IncidentRate { get; set; }
}

public class ChartDataViewModel
{
    public List<LabelValue> IncidentsByProject { get; set; } = new();
    public List<LabelValue> MonthlyManHoursTrend { get; set; } = new();
    public IncidentBreakdown Breakdown { get; set; } = new();
}

public class LabelValue
{
    public string Label { get; set; } = string.Empty;
    public decimal Value { get; set; }
}

public class IncidentBreakdown
{
    public int NearMisses { get; set; }
    public int FirstAid { get; set; }
    public int LostTimeInjuries { get; set; }
}
