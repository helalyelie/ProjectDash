using ProjectDash.Models.ViewModels;

namespace ProjectDash.Services;

public interface IProjectService
{
    Task<List<ProjectViewModel>> GetAllAsync();
    Task<ProjectViewModel?> GetByIdAsync(int id);
    Task<ProjectViewModel> CreateAsync(ProjectViewModel vm);
    Task<bool> UpdateAsync(ProjectViewModel vm);
    Task<bool> DeleteAsync(int id);
}
