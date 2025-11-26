using Microsoft.EntityFrameworkCore;
using Nfse.Api.Domain.Entity;

namespace Nfse.Api.Infrastructure.Context;

public class NfseDbContext : DbContext
{
    public NfseDbContext(DbContextOptions<NfseDbContext> options) : base(options)
    {
    }

    public DbSet<NotaFiscal> NotasFiscais => Set<NotaFiscal>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NotaFiscal>(entity =>
        {
            entity.ToTable("NotasFiscais");
            entity.HasKey(n => n.Id);

            entity.Property(n => n.Numero)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(n => n.CnpjPrestador)
                .IsRequired()
                .HasMaxLength(14);

            entity.Property(n => n.CnpjTomador)
                .IsRequired()
                .HasMaxLength(14);

            entity.Property(n => n.DescricaoServico)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(n => n.ValorTotal)
                .IsRequired()
                .HasColumnType("decimal(18,2)");
        });
    }
}