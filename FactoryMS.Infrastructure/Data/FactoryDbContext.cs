using FactoryMS.Domain.Entities;
using FactoryMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FactoryMS.Infrastructure.Data;

public class FactoryDbContext : DbContext
{
    public FactoryDbContext(DbContextOptions<FactoryDbContext> options) : base(options) { }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }
    public virtual DbSet<Furnace> Furnaces { get; set; }
    public virtual DbSet<CoilOrder> CoilOrders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Name).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.CreatedAt).IsRequired();
            entity.Property(u => u.UpdatedAt).IsRequired();
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.ToTable("Companies");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            entity.HasIndex(c => c.Name).IsUnique();
            entity.Property(c => c.ContactPerson).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Phone).IsRequired().HasMaxLength(15);
            entity.Property(c => c.Email).HasMaxLength(150);
            entity.Property(c => c.City).IsRequired().HasMaxLength(100);
            entity.HasMany(c => c.CoilOrders)
                .WithOne(o => o.Company)
                .HasForeignKey(o => o.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("Employees");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Phone).IsRequired().HasMaxLength(15);
            entity.HasIndex(e => e.Phone).IsUnique();
            entity.Property(e => e.Shift).IsRequired();
            entity.Property(e => e.Status).IsRequired().HasDefaultValue(EmployeeStatus.Active);
            entity.Property(e => e.CurrentSalary).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(e => e.OvertimeRatePerHour).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(e => e.OvertimeHours).HasColumnType("decimal(18,2)").HasDefaultValue(0m);
            entity.Property(e => e.AbsentDays).HasDefaultValue(0);
            entity.Property(e => e.JoiningDate).IsRequired();
        });

        modelBuilder.Entity<Furnace>(entity =>
        {
            entity.ToTable("Furnaces");
            entity.HasKey(f => f.Id);
            entity.Property(f => f.Name).IsRequired().HasMaxLength(50);
            entity.Property(f => f.Status).IsRequired().HasDefaultValue(FurnaceStatus.Available);
            entity.Property(f => f.EstimatedFreeAt).IsRequired(false);
            entity.HasOne(f => f.CurrentOrder)
                .WithMany()
                .HasForeignKey(f => f.CurrentOrderId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<CoilOrder>(entity =>
        {
            entity.ToTable("CoilOrders");
            entity.HasKey(o => o.Id);
            entity.Property(o => o.Weight).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(o => o.OrderDate).IsRequired();
            entity.Property(o => o.ExpectedDispatchDate).IsRequired();
            entity.Property(o => o.Status).IsRequired().HasDefaultValue(CoilOrderStatus.Received);
            entity.HasOne(o => o.Company)
                .WithMany(c => c.CoilOrders)
                .HasForeignKey(o => o.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(o => o.Furnace)
                .WithMany()
                .HasForeignKey(o => o.FurnaceId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        });

        base.OnModelCreating(modelBuilder);
    }
}
