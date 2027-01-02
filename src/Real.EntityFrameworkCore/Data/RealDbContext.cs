using Microsoft.EntityFrameworkCore;
using Real.Models;
using System;
using System.Collections.Generic;
using System.DomainModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Real.Data;

public class RealDbContext : DbContext
{
    public RealDbContext()
    {

    }

    public RealDbContext(DbContextOptions<RealDbContext> options)
        : base(options)
    {

    }

    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //{
    //    if (optionsBuilder.IsConfigured == false)
    //    {
    //        var dataSource = @"C:\temp\Real.db";

    //        optionsBuilder.UseSqlite($"Data Source={dataSource}");
    //    }
    //}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //modelBuilder.Entity<Financa>()
        //    .HasDiscriminator(x => x.TipoLancamentoId)
        //    .HasValue<Financa>(TipoLancamentoEnum.FinancaComum);

        modelBuilder.Entity<Apuracao>().HasKey(s => new { s.Competencia });
        modelBuilder.Entity<Apuracao>().Property(x => x.ValorPorCompetencia).HasPrecision(18, 2);
        modelBuilder.Entity<Apuracao>().Property(x => x.ValorPorData).HasPrecision(18, 2);

        modelBuilder.Entity<Recorrencia>().Property(x => x.Valor).HasPrecision(18, 2);

        modelBuilder.Entity<Financa>().Property(x => x.Valor).HasPrecision(18, 2);
        modelBuilder.Entity<Financa>().HasOne(x => x.Categoria).WithMany().HasForeignKey(x => x.CategoriaId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Lancamento>().Property(x => x.Valor).HasPrecision(18, 2);
        modelBuilder.Entity<Lancamento>().HasOne(x => x.Conta).WithMany().HasForeignKey(x => x.ContaId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Previsao>().Property(x => x.Valor).HasPrecision(18, 2);
        modelBuilder.Entity<Previsao>().HasOne(x => x.Categoria).WithMany().HasForeignKey(x => x.CategoriaId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Previsao>().HasIndex(x => new { x.CategoriaId, x.Mes }).IsUnique();

        //modelBuilder.Entity<Financa>().Property(x => x.ValorPrevisto).HasPrecision(18, 2);

        modelBuilder.Entity<Categoria>().HasOne(x => x.Icon).WithMany().HasForeignKey(x => x.IconId).OnDelete(DeleteBehavior.Restrict);

        //

        SeedData.Execute(modelBuilder);

        //

        base.OnModelCreating(modelBuilder);
    }

    public DbSet<Transacao> Transacoes { get; set; }
    public DbSet<Financa> Financas { get; set; }
    public DbSet<Lancamento> Lancamentos { get; set; }
    public DbSet<Previsao> Previsoes { get; set; }
    public DbSet<Recorrencia> Recorrencias { get; set; }
    public DbSet<Conta> Contas { get; set; }
    public DbSet<Apuracao> Apuracoes { get; set; }
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Icon> Icons { get; set; }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        RenewVersions();

        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        RenewVersions();

        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void RenewVersions()
    {
        var changed = ChangeTracker.Entries<Entity>()
            .Where(x => x.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .Select(x => x.Entity)
            .ToHashSet();

        changed.UnionWith(GetTransacoes(changed));

        foreach (var entity in changed)
        {
            entity.Version = Guid.CreateVersion7().ToByteArray();
        }
    }

    // A Version da transação é dela inteira: mudar só uma finança ou só um lançamento também conta.
    private IEnumerable<Transacao> GetTransacoes(IEnumerable<Entity> entities)
    {
        var ids = entities
            .Select(entity => entity switch
            {
                Financa part => part.TransacaoId,
                Lancamento part => part.TransacaoId,
                _ => default(Guid?)
            })
            .ToHashSet();

        return Transacoes.Local.Where(x => ids.Contains(x.Id));
    }
}
