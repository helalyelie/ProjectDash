using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectDash.Models.Entities;

public class MonthlyRecord
{
    public int Id { get; set; }

    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public DateTime RecordDate { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal ManHours { get; set; }

    public int Incidents { get; set; }
    public int Observations { get; set; }
    public int NearMisses { get; set; }
    public int FirstAid { get; set; }
    public int LostTimeInjuries { get; set; }

    public bool IsDeleted { get; set; }
}
