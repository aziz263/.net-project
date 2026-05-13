using DabManager.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DabManager.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Banque> Banques => Set<Banque>();
    public DbSet<Dab> Dabs => Set<Dab>();
    public DbSet<CompteBancaire> ComptesBancaires => Set<CompteBancaire>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<TransactionRetrait> TransactionsRetraits => Set<TransactionRetrait>();
    public DbSet<TransactionTransfert> TransactionsTransferts => Set<TransactionTransfert>();
    public DbSet<CarteBancaire> CartesBancaires => Set<CarteBancaire>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Banque>(entity =>
        {
            entity.ToTable("Banques");
            entity.HasKey(b => b.Id);
            entity.HasIndex(b => b.Code).IsUnique();
            entity.HasIndex(b => b.Email).IsUnique();
            entity.Property(b => b.Nom).HasMaxLength(120).IsRequired();
            entity.Property(b => b.Email).HasMaxLength(150).IsRequired();
        });

        builder.Entity<Dab>(entity =>
        {
            entity.ToTable("Dabs");
            entity.HasKey(d => d.Id);
            entity.HasIndex(d => d.DabId).IsUnique();
            entity.Property(d => d.DabId).HasMaxLength(30).IsRequired();
            entity.Property(d => d.Localisation).HasMaxLength(160).IsRequired();
        });

        builder.Entity<CompteBancaire>(entity =>
        {
            entity.ToTable("ComptesBancaires");
            entity.HasKey(c => c.Id);
            entity.HasIndex(c => c.NumeroCompte).IsUnique();
            entity.Property(c => c.NumeroCompte).HasMaxLength(24).IsRequired();
            entity.Property(c => c.Proprietaire).HasMaxLength(100).IsRequired();
            entity.Property(c => c.Solde).HasPrecision(18, 2);
            entity.Property(c => c.Type).HasConversion<string>().HasMaxLength(20);

            entity.HasOne(c => c.Banque)
                .WithMany(b => b.Comptes)
                .HasForeignKey(c => c.BanqueId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Transaction>(entity =>
        {
            entity.ToTable("Transactions");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Libelle).HasMaxLength(120).IsRequired();
            entity.Property(t => t.Montant).HasPrecision(18, 2);
            entity.HasDiscriminator<string>("TypeTransaction")
                .HasValue<TransactionRetrait>("Retrait")
                .HasValue<TransactionTransfert>("Transfert");

            entity.HasOne(t => t.CompteBancaire)
                .WithMany(c => c.Transactions)
                .HasForeignKey(t => t.CompteBancaireId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(t => t.Dab)
                .WithMany(d => d.Transactions)
                .HasForeignKey(t => t.DabIdRef)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<TransactionRetrait>(entity =>
        {
            entity.Property(t => t.AvecAgence).HasDefaultValue(false);
        });

        builder.Entity<TransactionTransfert>(entity =>
        {
            entity.Property(t => t.NumeroCompteDestinataire).HasMaxLength(24).IsRequired();
        });

        builder.Entity<CarteBancaire>(entity =>
        {
            entity.ToTable("CartesBancaires");
            entity.HasKey(c => c.Id);
            entity.HasIndex(c => c.NumeroCarte).IsUnique();
            entity.Property(c => c.NumeroCarte).HasMaxLength(30).IsRequired();

            entity.HasOne(c => c.CompteBancaire)
                .WithMany(c => c.Cartes)
                .HasForeignKey(c => c.CompteBancaireId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("AuditLogs");
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Action).HasMaxLength(80).IsRequired();
            entity.Property(a => a.Utilisateur).HasMaxLength(120);
            entity.Property(a => a.Details).HasMaxLength(250);
        });
    }
}
