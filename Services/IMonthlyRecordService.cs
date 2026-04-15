using ProjectDash.Models.ViewModels;

namespace ProjectDash.Services;

public interface IMonthlyRecordService
{
    Task<List<MonthlyRecordViewModel>> GetAsync(int? projectId, DateTime? from, DateTime? to);
    Task<MonthlyRecordViewModel?> GetByIdAsync(int id);
    Task<MonthlyRecordViewModel> CreateAsync(MonthlyRecordViewModel vm);
    Task<bool> UpdateAsync(MonthlyRecordViewModel vm);
    Task<bool> DeleteAsync(int id);
}
