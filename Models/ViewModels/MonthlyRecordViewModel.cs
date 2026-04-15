using System.ComponentModel.DataAnnotations;

namespace ProjectDash.Models.ViewModels;

public class MonthlyRecordViewModel
{
    public int Id { get; set; }

    [Required]
    public int ProjectId { get; set; }

    public string? ProjectName { get; set; }
    public string? ProjectCode { get; set; }

    [Required]
    public DateTime RecordDate { get; set; }

    public decimal ManHours { get; set; }
    public int Incidents { get; set; }
    public int Observations { get; set; }
    public int NearMisses { get; set; }
    public int FirstAid { get; set; }
    public int LostTimeInjuries { get; set; }
}
