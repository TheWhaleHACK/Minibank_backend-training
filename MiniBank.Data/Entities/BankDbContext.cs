using Microsoft.EntityFrameworkCore;
using MiniBank.Data.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
namespace MiniBank.Data;

public class BankDbContext : DbContext
{
      public BankDbContext(DbContextOptions<BankDbContext> options) : base(options)
      {
      }
      public DbSet<AccountEntity> Accounts => Set<AccountEntity>();
      public DbSet<OperationEntity> Operations => Set<OperationEntity>();
      protected override void OnModelCreating(ModelBuilder modelBuilder)
      {
            modelBuilder.Entity<AccountEntity>(entity =>
            {
                  entity.ToTable("accounts", table =>
          {
                table.HasCheckConstraint(
            "accounts_balance_check",
            "balance >= 0");
          });
                  entity.HasKey(x => x.Id)
              .HasName("accounts_pkey");
                  entity.Property(x => x.Id)
                .HasColumnName("id")
                .UseIdentityAlwaysColumn();
                  entity.Property(x => x.Owner)
                .HasColumnName("owner")
                .HasMaxLength(100);
                  entity.Property(x => x.Balance)
              .HasColumnName("balance")
              .HasPrecision(18, 2);
                  entity.Property(x => x.Version)
              .IsRowVersion();
                  entity.Property(x => x.IsActive)
              .HasColumnName("is_active")
              .HasDefaultValue(true);
            });
            modelBuilder.Entity<OperationEntity>(entity =>
            {
                  entity.ToTable("operations", table =>
          {
                table.HasCheckConstraint(
            "operations_amount_check",
            "amount > 0");
          });
                  entity.HasKey(x => x.Id)
              .HasName("operations_pkey");
                  entity.HasIndex(x => new { x.AccountId, x.CreatedAt })
                  .IsDescending(false, true)
                .HasDatabaseName("ix_operations_account_created_at");
                  entity.Property(x => x.Id)
                    .HasColumnName("id")
                    .UseIdentityAlwaysColumn();
                  entity.Property(x => x.AccountId)
                .HasColumnName("account_id");
                  entity.Property(x => x.Type)
                .HasColumnName("type")
                .HasMaxLength(20);
                  entity.Property(x => x.Amount)
                .HasColumnName("amount")
                .HasPrecision(18, 2);
                  entity.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("now()");
                  entity.HasOne(x => x.Account)
                  .WithMany(x => x.Operations)
                  .HasForeignKey(x => x.AccountId)
                  .HasConstraintName("operations_account_id_fkey")
                  .OnDelete(DeleteBehavior.NoAction);
            });
      }
      protected override void ConfigureConventions(
    ModelConfigurationBuilder configurationBuilder)
      {
            configurationBuilder.Conventions.Remove(
                typeof(ForeignKeyIndexConvention));
      }
}