using DevPath.Api.Data;
using DevPath.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DevPath.Api.Repositories;

public interface ITecnologiaRepository
{
    Task<List<Tecnologia>> GetAllAsync();
    Task<Tecnologia?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> HasVinculosAsync(int tecnologiaId);
    Task<bool> NameExistsAsync(string nome, int? ignoreId = null);
    Task AddAsync(Tecnologia tecnologia);
    void Update(Tecnologia tecnologia);
    void Remove(Tecnologia tecnologia);
    Task SaveChangesAsync();
}

public class TecnologiaRepository : ITecnologiaRepository
{
    private readonly DevPathDbContext _db;

    public TecnologiaRepository(DevPathDbContext db)
    {
        _db = db;
    }

    public Task<List<Tecnologia>> GetAllAsync()
        => _db.Tecnologias.AsNoTracking().OrderBy(t => t.Id).ToListAsync();

    public Task<Tecnologia?> GetByIdAsync(int id)
        => _db.Tecnologias.FirstOrDefaultAsync(t => t.Id == id);

    public Task<bool> ExistsAsync(int id)
        => _db.Tecnologias.AnyAsync(t => t.Id == id);

    public Task<bool> HasVinculosAsync(int tecnologiaId)
        => _db.TecnologiaArea.AnyAsync(ta => ta.TecnologiaId == tecnologiaId);

    public Task<bool> NameExistsAsync(string nome, int? ignoreId = null)
        => _db.Tecnologias.AnyAsync(t => t.Nome.ToLower() == nome.ToLower()
            && (ignoreId == null || t.Id != ignoreId.Value));

    public async Task AddAsync(Tecnologia tecnologia)
        => await _db.Tecnologias.AddAsync(tecnologia);

    public void Update(Tecnologia tecnologia)
        => _db.Tecnologias.Update(tecnologia);

    public void Remove(Tecnologia tecnologia)
        => _db.Tecnologias.Remove(tecnologia);

    public Task SaveChangesAsync()
        => _db.SaveChangesAsync();
}
