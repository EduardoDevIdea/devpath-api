using DevPath.Api.Data;
using DevPath.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DevPath.Api.Repositories;

public interface ITecnologiaAreaRepository
{
    Task<List<TecnologiaArea>> GetByAreaAsync(int areaId);
    Task<List<TecnologiaArea>> GetAllWithDetailsAsync();
    Task<TecnologiaArea?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int areaId, int tecnologiaId, int? ignoreId = null);
    Task AddAsync(TecnologiaArea link);
    void Update(TecnologiaArea link);
    void Remove(TecnologiaArea link);
    Task SaveChangesAsync();
}

public class TecnologiaAreaRepository : ITecnologiaAreaRepository
{
    private readonly DevPathDbContext _db;

    public TecnologiaAreaRepository(DevPathDbContext db)
    {
        _db = db;
    }

    public Task<List<TecnologiaArea>> GetByAreaAsync(int areaId)
        => _db.TecnologiaArea
            .AsNoTracking()
            .Include(ta => ta.Tecnologia)
            .Include(ta => ta.Nivel)
            .Where(ta => ta.AreaId == areaId)
            .OrderBy(ta => ta.Nivel!.Numero)
            .ThenBy(ta => ta.Tecnologia!.Nome)
            .ToListAsync();

    public Task<List<TecnologiaArea>> GetAllWithDetailsAsync()
        => _db.TecnologiaArea
            .AsNoTracking()
            .Include(ta => ta.Tecnologia)
            .Include(ta => ta.Nivel)
            .ToListAsync();

    public Task<TecnologiaArea?> GetByIdAsync(int id)
        => _db.TecnologiaArea
            .Include(ta => ta.Tecnologia)
            .Include(ta => ta.Nivel)
            .FirstOrDefaultAsync(ta => ta.Id == id);

    public Task<bool> ExistsAsync(int areaId, int tecnologiaId, int? ignoreId = null)
        => _db.TecnologiaArea.AnyAsync(ta => ta.AreaId == areaId
            && ta.TecnologiaId == tecnologiaId
            && (ignoreId == null || ta.Id != ignoreId.Value));

    public async Task AddAsync(TecnologiaArea link)
        => await _db.TecnologiaArea.AddAsync(link);

    public void Update(TecnologiaArea link)
        => _db.TecnologiaArea.Update(link);

    public void Remove(TecnologiaArea link)
        => _db.TecnologiaArea.Remove(link);

    public Task SaveChangesAsync()
        => _db.SaveChangesAsync();
}
