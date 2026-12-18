using Microsoft.EntityFrameworkCore;

namespace DevPath.Api.Data;

public class DevPathDbContext : DbContext
{
    public DevPathDbContext(DbContextOptions<DevPathDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}
