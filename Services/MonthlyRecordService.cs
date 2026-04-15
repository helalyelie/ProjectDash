using Microsoft.EntityFrameworkCore;
using ProjectDash.Data;
using ProjectDash.Models.Entities;
using ProjectDash.Models.ViewModels;

namespace ProjectDash.Services;

public class MonthlyRecordService : IMonthlyRecordService
{
    private readonly ApplicationDbContext _db;

    public MonthlyRecordService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<MonthlyRecordViewModel>> GetAsync(int? projectId, DateTime? from, DateTime? to)
    {
        var q = _db.MonthlyRecords
            .AsNoTracking()
            .Include(r => r.Project)
            .AsQueryable();

        if (projectId.HasValue) q = q.Where(r => r.ProjectId == projectId.Value);
        if (from.HasValue) q = q.Where(r => r.RecordDate >= from.Value);
        if (to.HasValue) q = q.Where(r => r.RecordDate <= to.Value);

        return await q
            .OrderByDescending(r => r.RecordDate)
            .ThenBy(r => r.Project.Name)
            .Select(r => new MonthlyRecordViewModel
            {
                Id = r.Id,
                ProjectId = r.ProjectId,
                ProjectName = r.Project.Name,
                ProjectCode = r.Project.Code,
                RecordDate = r.RecordDate,
                ManHours = r.ManHours,
                Incidents = r.Incidents,
                Observations = r.Observations,
                NearMisses = r.NearMisses,
                FirstAid = r.FirstAid,
                LostTimeInjuries = r.LostTimeInjuries
            })
            .ToListAsync();
    }

    public async Task<MonthlyRecordViewModel?> GetByIdAsync(int id) =>
        await _db.MonthlyRecords
            .AsNoTracking()
            .Include(r => r.Project)
            .Where(r => r.Id == id)
            .Select(r => new MonthlyRecordViewModel
            {
                Id = r.Id,
                ProjectId = r.ProjectId,
                ProjectName = r.Project.Name,
                ProjectCode = r.Project.Code,
                RecordDate = r.RecordDate,
                ManHours = r.ManHours,
                Incidents = r.Incidents,
                Observations = r.Observations,
                NearMisses = r.NearMisses,
                FirstAid = r.FirstAid,
                LostTimeInjuries = r.LostTimeInjuries
            })
            .FirstOrDefaultAsync();

    public async Task<MonthlyRecordViewModel> CreateAsync(MonthlyRecordViewModel vm)
    {
        var e = new MonthlyRecord
        {
            ProjectId = vm.ProjectId,
            RecordDate = vm.RecordDate,
            ManHours = vm.ManHours,
            Incidents = vm.Incidents,
            Observations = vm.Observations,
            NearMisses = vm.NearMisses,
            FirstAid = vm.FirstAid,
            LostTimeInjuries = vm.LostTimeInjuries
        };
        _db.MonthlyRecords.Add(e);
        await _db.SaveChangesAsync();
        vm.Id = e.Id;
        return vm;
    }

    public async Task<bool> UpdateAsync(MonthlyRecordViewModel vm)
    {
        var e = await _db.MonthlyRecords.FindAsync(vm.Id);
        if (e is null) return false;
        e.ProjectId = vm.ProjectId;
        e.RecordDate = vm.RecordDate;
        e.ManHours = vm.ManHours;
        e.Incidents = vm.Incidents;
        e.Observations = vm.Observations;
        e.NearMisses = vm.NearMisses;
        e.FirstAid = vm.FirstAid;
        e.LostTimeInjuries = vm.LostTimeInjuries;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var e = await _db.MonthlyRecords.FindAsync(id);
        if (e is null) return false;
        e.IsDeleted = true; // soft delete
        await _db.SaveChangesAsync();
        return true;
    }
}
