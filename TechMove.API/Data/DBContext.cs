#nullable disable
using Microsoft.EntityFrameworkCore;
using TechMove.API.Data;
using TechMove.API.Models;
using TechMove.API.Interfaces;

namespace TechMove.API.Data;

public partial class DBContext : DbContext
{
    public DBContext(DbContextOptions<DBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Contract> Contracts { get; set; }

    public virtual DbSet<ServiceRequest> ServiceRequests { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.ClientID).HasName("PK__Clients__E67E1A04D1D1122F");

            entity.Property(e => e.ClientID).HasColumnName("ClientID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("date");
            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.Phone)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(e => e.Region)
                .IsRequired()
                .HasMaxLength(100);
        });

        modelBuilder.Entity<Contract>(entity =>
        {
            entity.HasKey(e => e.ContractID).HasName("PK__Contract__C90D34099C4B59C0");

            entity.Property(e => e.ContractID).HasColumnName("ContractID");
            entity.Property(e => e.ClientID).HasColumnName("ClientID");
            entity.Property(e => e.FilePath).HasMaxLength(255);
            entity.Property(e => e.UploadDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Client).WithMany(p => p.Contracts)
                .HasForeignKey(d => d.ClientID)
                .HasConstraintName("FK_Contracts_Clients");
        });

        modelBuilder.Entity<ServiceRequest>(entity =>
        {
            entity.HasKey(e => e.ServiceRequestID).HasName("PK__ServiceR__790F6CABF837C901");

            entity.Property(e => e.ServiceRequestID).HasColumnName("ServiceRequestID");
            entity.Property(e => e.ClientID).HasColumnName("ClientID");
            entity.Property(e => e.CompletedDate).HasColumnType("date");
            entity.Property(e => e.ContractID).HasColumnName("ContractID");
            entity.Property(e => e.Cost).HasColumnType("decimal(7, 2)");
            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.ReferenceNumber).HasMaxLength(20);
            entity.Property(e => e.RequestedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Client).WithMany(p => p.ServiceRequests)
                .HasForeignKey(d => d.ClientID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ServiceRe__Clien__5EBF139D");

            entity.HasOne(d => d.Contract).WithMany(p => p.ServiceRequests)
                .HasForeignKey(d => d.ContractID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ServiceRe__Contr__5FB337D6");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserID).HasName("PK__Users__1788CCAC64087203");

            entity.Property(e => e.UserID).HasColumnName("UserID");
            entity.Property(e => e.ClientID).HasColumnName("ClientID");
            entity.Property(e => e.Password)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Username)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(d => d.Client).WithMany(p => p.Users)
                .HasForeignKey(d => d.ClientID)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Users_Clients");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}