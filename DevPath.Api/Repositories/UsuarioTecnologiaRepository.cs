using DevPath.Api.Data;
using DevPath.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DevPath.Api.Repositories;

public interface IUsuarioTecnologiaRepository
{
    Task<List<int>> GetTecnologiaIdsAsync(int usuarioId);
    Task<List<UsuarioTecnologia>> GetByUsuarioIdAsync(int usuarioId);
    Task AddRangeAsync(IEnumerable<UsuarioTecnologia> links);
    void RemoveRange(IEnumerable<UsuarioTecnologia> links);
    Task SaveChangesAsync();
}

public class UsuarioTecnologiaRepository : IUsuarioTecnologiaRepository
{
    private readonly DevPathDbContext _db;

    public UsuarioTecnologiaRepository(DevPathDbContext db)
    {
        _db = db;
    }

    public Task<List<int>> GetTecnologiaIdsAsync(int usuarioId)
        => _db.UsuarioTecnologia
            .AsNoTracking()
            .Where(ut => ut.UsuarioId == usuarioId)
            .OrderBy(ut => ut.TecnologiaId)
            .Select(ut => ut.TecnologiaId)
            .ToListAsync();

    public Task<List<UsuarioTecnologia>> GetByUsuarioIdAsync(int usuarioId)
        => _db.UsuarioTecnologia
            .Where(ut => ut.UsuarioId == usuarioId)
            .ToListAsync();

    public async Task AddRangeAsync(IEnumerable<UsuarioTecnologia> links)
        => await _db.UsuarioTecnologia.AddRangeAsync(links);

    public void RemoveRange(IEnumerable<UsuarioTecnologia> links)
        => _db.UsuarioTecnologia.RemoveRange(links);

    public Task SaveChangesAsync()
        => _db.SaveChangesAsync();
}
