using DevPath.Api.Data;
using DevPath.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DevPath.Api.Repositories;

public interface INivelAreaRepository
{
    Task<List<NivelArea>> GetByAreaAsync(int areaId);
    Task<List<NivelArea>> GetAllOrderedAsync();
    Task<NivelArea?> GetByIdAsync(int id);
    Task<bool> HasTecnologiaAreaAsync(int nivelId);
    Task<bool> NameExistsAsync(int areaId, string nome, int? ignoreId = null);
    Task<bool> NumeroExistsAsync(int areaId, int numero, int? ignoreId = null);
    Task AddAsync(NivelArea nivel);
    void Update(NivelArea nivel);
    void Remove(NivelArea nivel);
    Task SaveChangesAsync();
}

public class NivelAreaRepository : INivelAreaRepository
{
    private readonly DevPathDbContext _db;

    public NivelAreaRepository(DevPathDbContext db)
    {
        _db = db;
    }

    public Task<List<NivelArea>> GetByAreaAsync(int areaId)
        => _db.NiveisArea.AsNoTracking()
            .Where(n => n.AreaId == areaId)
            .OrderBy(n => n.Numero)
            .ToListAsync();

    public Task<List<NivelArea>> GetAllOrderedAsync()
        => _db.NiveisArea.AsNoTracking()
            .OrderBy(n => n.AreaId)
            .ThenBy(n => n.Numero)
            .ToListAsync();

    public Task<NivelArea?> GetByIdAsync(int id)
        => _db.NiveisArea.FirstOrDefaultAsync(n => n.Id == id);

    public Task<bool> HasTecnologiaAreaAsync(int nivelId)
        => _db.TecnologiaArea.AnyAsync(ta => ta.NivelId == nivelId);

    public Task<bool> NameExistsAsync(int areaId, string nome, int? ignoreId = null)
        => _db.NiveisArea.AnyAsync(n => n.AreaId == areaId
            && n.Nome.ToLower() == nome.ToLower()
            && (ignoreId == null || n.Id != ignoreId.Value));

    public Task<bool> NumeroExistsAsync(int areaId, int numero, int? ignoreId = null)
        => _db.NiveisArea.AnyAsync(n => n.AreaId == areaId
            && n.Numero == numero
            && (ignoreId == null || n.Id != ignoreId.Value));

    public async Task AddAsync(NivelArea nivel)
        => await _db.NiveisArea.AddAsync(nivel);

    public void Update(NivelArea nivel)
        => _db.NiveisArea.Update(nivel);

    public void Remove(NivelArea nivel)
        => _db.NiveisArea.Remove(nivel);

    public Task SaveChangesAsync()
        => _db.SaveChangesAsync();
}
