using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace QuanlydiemProject.Models;

public partial class QldContext : DbContext
{
    public QldContext()
    {
    }

    public QldContext(DbContextOptions<QldContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<Lop> Lops { get; set; }

    public virtual DbSet<Mark> Marks { get; set; }

    public virtual DbSet<MonHoc> MonHocs { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<ThuocLop> ThuocLops { get; set; }

    public virtual DbSet<User> Users { get; set; }


    private string getConnectionString()
    {
        string connectionString;
        IConfiguration config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", true, true)
            .Build();
        connectionString = config["ConnectionStrings:DefaultConnection"];
        return connectionString;
    }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer(getConnectionString());

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Course__3214EC07FBA5EE0B");

            entity.ToTable("Course");

            entity.Property(e => e.MaMon)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasOne(d => d.IdLopNavigation).WithMany(p => p.Courses)
                .HasForeignKey(d => d.IdLop)
                .HasConstraintName("FK__Course__IdLop__46E78A0C");

            entity.HasOne(d => d.MaMonNavigation).WithMany(p => p.Courses)
                .HasForeignKey(d => d.MaMon)
                .HasConstraintName("FK__Course__MaMon__47DBAE45");

            entity.HasOne(d => d.TeacherNavigation).WithMany(p => p.Courses)
                .HasForeignKey(d => d.Teacher)
                .HasConstraintName("FK__Course__Teacher__48CFD27E");
        });

        modelBuilder.Entity<Lop>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Lop__3214EC0754048831");

            entity.ToTable("Lop");

            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.TenLop).HasMaxLength(100);
        });

        modelBuilder.Entity<Mark>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__MARK__3214EC07F0C23FE6");

            entity.ToTable("MARK");

            entity.HasOne(d => d.Course).WithMany(p => p.Marks)
                .HasForeignKey(d => d.CourseId)
                .HasConstraintName("FK__MARK__CourseId__4AB81AF0");

            entity.HasOne(d => d.User).WithMany(p => p.Marks)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__MARK__UserId__49C3F6B7");
        });

        modelBuilder.Entity<MonHoc>(entity =>
        {
            entity.HasKey(e => e.MaMon).HasName("PK__MonHoc__3A5B29A8E28385E9");

            entity.ToTable("MonHoc");

            entity.Property(e => e.MaMon)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.TenMon).HasMaxLength(100);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Role__8AFACE1AE5EBC5CA");

            entity.ToTable("Role");

            entity.Property(e => e.RoleName).HasMaxLength(200);
            entity.Property(e => e.Status).HasColumnName("status");
        });

        modelBuilder.Entity<ThuocLop>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ThuocLop__3214EC078DBA03AB");

            entity.ToTable("ThuocLop");

            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.IdLopNavigation).WithMany(p => p.ThuocLops)
                .HasForeignKey(d => d.IdLop)
                .HasConstraintName("FK__ThuocLop__IdLop__45F365D3");

            entity.HasOne(d => d.User).WithMany(p => p.ThuocLops)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__ThuocLop__UserID__44FF419A");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__User__1788CCACF013E7F4");

            entity.ToTable("User");

            entity.HasIndex(e => e.Mssv, "UQ__User__6CB3B7F8D7BA31F8").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Mssv)
                .HasMaxLength(100)
                .HasColumnName("MSSV");
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UserName).HasMaxLength(100);

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK__User__RoleId__440B1D61");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
