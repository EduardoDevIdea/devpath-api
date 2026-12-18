using DevPath.Api.Data;
using DevPath.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DevPath.Api.Repositories;

public interface ISuporteRepository
{
    Task<List<Suporte>> GetAllAsync();
    Task<Suporte?> GetByIdAsync(int id);
    Task<Suporte?> GetByEmailAsync(string email);
    Task<int> CountAsync();
    Task<bool> EmailExistsAsync(string email, int? ignoreId = null);
    Task AddAsync(Suporte suporte);
    void Update(Suporte suporte);
    void Remove(Suporte suporte);
    Task SaveChangesAsync();
}

public class SuporteRepository : ISuporteRepository
{
    private readonly DevPathDbContext _db;

    public SuporteRepository(DevPathDbContext db)
    {
        _db = db;
    }

    public Task<List<Suporte>> GetAllAsync()
        => _db.Suportes.AsNoTracking().OrderBy(s => s.Id).ToListAsync();

    public Task<Suporte?> GetByIdAsync(int id)
        => _db.Suportes.FirstOrDefaultAsync(s => s.Id == id);

    public Task<Suporte?> GetByEmailAsync(string email)
        => _db.Suportes.FirstOrDefaultAsync(s => s.Email == email);

    public Task<int> CountAsync()
        => _db.Suportes.CountAsync();

    public Task<bool> EmailExistsAsync(string email, int? ignoreId = null)
        => _db.Suportes.AnyAsync(s => s.Email == email && (ignoreId == null || s.Id != ignoreId.Value));

    public async Task AddAsync(Suporte suporte)
        => await _db.Suportes.AddAsync(suporte);

    public void Update(Suporte suporte)
        => _db.Suportes.Update(suporte);

    public void Remove(Suporte suporte)
        => _db.Suportes.Remove(suporte);

    public Task SaveChangesAsync()
        => _db.SaveChangesAsync();
}
