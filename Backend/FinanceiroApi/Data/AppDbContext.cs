using FinanceiroApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceiroApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Pessoa> Pessoas => Set<Pessoa>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Transacao> Transacoes => Set<Transacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Soft Delete Global Query Filters
        modelBuilder.Entity<Pessoa>().HasQueryFilter(p => p.DeletedAt == null);
        modelBuilder.Entity<Categoria>().HasQueryFilter(c => c.DeletedAt == null);
        modelBuilder.Entity<Transacao>().HasQueryFilter(t => t.DeletedAt == null);
    }
}
