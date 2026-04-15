using Microsoft.EntityFrameworkCore;
using ProjectDash.Data;
using ProjectDash.Models.Entities;
using ProjectDash.Models.ViewModels;

namespace ProjectDash.Services;

public class ProjectService : IProjectService
{
    private readonly ApplicationDbContext _db;

    public ProjectService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<ProjectViewModel>> GetAllAsync() =>
        await _db.Projects
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .Select(p => new ProjectViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Code = p.Code,
                Region = p.Region,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync();

    public async Task<ProjectViewModel?> GetByIdAsync(int id) =>
        await _db.Projects
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new ProjectViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Code = p.Code,
                Region = p.Region,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt
            })
            .FirstOrDefaultAsync();

    public async Task<ProjectViewModel> CreateAsync(ProjectViewModel vm)
    {
        var entity = new Project
        {
            Name = vm.Name,
            Code = vm.Code,
            Region = vm.Region,
            IsActive = vm.IsActive
        };
        _db.Projects.Add(entity);
        await _db.SaveChangesAsync();
        vm.Id = entity.Id;
        vm.CreatedAt = entity.CreatedAt;
        return vm;
    }

    public async Task<bool> UpdateAsync(ProjectViewModel vm)
    {
        var entity = await _db.Projects.FindAsync(vm.Id);
        if (entity is null) return false;
        entity.Name = vm.Name;
        entity.Code = vm.Code;
        entity.Region = vm.Region;
        entity.IsActive = vm.IsActive;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _db.Projects.FindAsync(id);
        if (entity is null) return false;
        _db.Projects.Remove(entity);
        await _db.SaveChangesAsync();
        return true;
    }
}
