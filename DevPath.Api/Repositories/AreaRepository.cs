using DevPath.Api.Data;
using DevPath.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DevPath.Api.Repositories;

public interface IAreaRepository
{
    Task<List<Area>> GetAllAsync();
    Task<Area?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> HasNiveisAsync(int areaId);
    Task<bool> HasTecnologiaAreaAsync(int areaId);
    Task<bool> NameExistsAsync(string nome, int? ignoreId = null);
    Task AddAsync(Area area);
    void Update(Area area);
    void Remove(Area area);
    Task SaveChangesAsync();
}

public class AreaRepository : IAreaRepository
{
    private readonly DevPathDbContext _db;

    public AreaRepository(DevPathDbContext db)
    {
        _db = db;
    }

    public Task<List<Area>> GetAllAsync()
        => _db.Areas.AsNoTracking().OrderBy(a => a.Id).ToListAsync();

    public Task<Area?> GetByIdAsync(int id)
        => _db.Areas.FirstOrDefaultAsync(a => a.Id == id);

    public Task<bool> ExistsAsync(int id)
        => _db.Areas.AnyAsync(a => a.Id == id);

    public Task<bool> HasNiveisAsync(int areaId)
        => _db.NiveisArea.AnyAsync(n => n.AreaId == areaId);

    public Task<bool> HasTecnologiaAreaAsync(int areaId)
        => _db.TecnologiaArea.AnyAsync(ta => ta.AreaId == areaId);

    public Task<bool> NameExistsAsync(string nome, int? ignoreId = null)
        => _db.Areas.AnyAsync(a => a.Nome.ToLower() == nome.ToLower()
            && (ignoreId == null || a.Id != ignoreId.Value));

    public async Task AddAsync(Area area)
        => await _db.Areas.AddAsync(area);

    public void Update(Area area)
        => _db.Areas.Update(area);

    public void Remove(Area area)
        => _db.Areas.Remove(area);

    public Task SaveChangesAsync()
        => _db.SaveChangesAsync();
}
