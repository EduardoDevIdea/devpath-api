using DevPath.Api.Data;
using DevPath.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DevPath.Api.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario?> GetByIdAsync(int id);
    Task<Usuario?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email, int? ignoreId = null);
    Task AddAsync(Usuario usuario);
    void Update(Usuario usuario);
    Task SaveChangesAsync();
}

public class UsuarioRepository : IUsuarioRepository
{
    private readonly DevPathDbContext _db;

    public UsuarioRepository(DevPathDbContext db)
    {
        _db = db;
    }

    public Task<Usuario?> GetByIdAsync(int id)
        => _db.Usuarios.FirstOrDefaultAsync(u => u.Id == id);

    public Task<Usuario?> GetByEmailAsync(string email)
        => _db.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

    public Task<bool> EmailExistsAsync(string email, int? ignoreId = null)
        => _db.Usuarios.AnyAsync(u => u.Email == email && (ignoreId == null || u.Id != ignoreId.Value));

    public async Task AddAsync(Usuario usuario)
        => await _db.Usuarios.AddAsync(usuario);

    public void Update(Usuario usuario)
        => _db.Usuarios.Update(usuario);

    public Task SaveChangesAsync()
        => _db.SaveChangesAsync();
}
