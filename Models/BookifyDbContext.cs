using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Bookify.Models;

public partial class BookifyDbContext : DbContext
{
    public BookifyDbContext()
    {
    }

    public BookifyDbContext(DbContextOptions<BookifyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Appointment> Appointments { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Business> Businesses { get; set; }

    public DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<BusinessHour> BusinessHours { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<TimeSlot> TimeSlots { get; set; }

    public DbSet<Favorite> Favorites { get; set; }

    public virtual DbSet<VwAvailableSlot> VwAvailableSlots { get; set; }

    public virtual DbSet<VwBusinessAppointment> VwBusinessAppointments { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-RFHC6TB\\MSSQLSERVER01;Database=BookifyDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.AppointmentId).HasName("PK__Appointm__8ECDFCC28CCAD664");

            entity.HasIndex(e => new { e.BusinessId, e.AppointmentDate }, "IX_Appointments_Business_Date");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Booked");

            entity.HasOne(d => d.Business).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.BusinessId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Appointme__Busin__49C3F6B7");

            entity.HasOne(d => d.Slot).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.SlotId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Appointme__SlotI__4AB81AF0");

            entity.HasOne(d => d.User).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Appointme__UserI__48CFD27E");

            entity.HasOne(d => d.Service)
                .WithMany(p => p.Appointments)
                .HasForeignKey(d => d.ServiceId);
        });

        modelBuilder.Entity<Business>(entity =>
        {
            entity.HasKey(e => e.BusinessId).HasName("PK__Business__F1EAA36EDFC3CFFC");

            entity.HasIndex(e => e.Email, "IX_Businesses_Email").IsUnique();

            entity.HasIndex(e => e.Name, "IX_Businesses_Name");

            entity.HasIndex(e => e.Email, "UQ__Business__A9D1053438DECA56").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.Location).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.PhoneNumber).HasMaxLength(30);
            entity.Property(e => e.PricePerSlot).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Thumbnail).HasMaxLength(255);

            entity.HasOne(d => d.Category).WithMany(p => p.Businesses)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK__Businesse__Categ__403A8C7D");
        });

        modelBuilder.Entity<BusinessHour>(entity =>
        {
            entity.HasKey(e => e.HourId).HasName("PK__Business__18DFA35E49D1BCBC");

            entity.HasOne(d => d.Business).WithMany(p => p.BusinessHours)
                .HasForeignKey(d => d.BusinessId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__BusinessH__Busin__534D60F1");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__Categori__19093A0B9E47EBC5");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__Payments__9B556A384B7D39FD");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PaymentReference).HasMaxLength(100);
            entity.Property(e => e.PaymentStatus)
                .HasMaxLength(50)
                .HasDefaultValue("Pending");

            entity.HasOne(d => d.Appointment).WithMany(p => p.Payments)
                .HasForeignKey(d => d.AppointmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Payments__Appoin__5812160E");
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.ReviewId).HasName("PK__Reviews__74BC79CEFCA3E729");

            entity.Property(e => e.Comment).HasMaxLength(500);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Business).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.BusinessId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Reviews__Busines__5070F446");

            entity.HasOne(d => d.User).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Reviews__UserId__4F7CD00D");
        });

        modelBuilder.Entity<TimeSlot>(entity =>
        {
            entity.HasKey(e => e.SlotId).HasName("PK__TimeSlot__0A124AAFE561D8C3");

            entity.HasIndex(e => new { e.BusinessId, e.SlotDate }, "IX_TimeSlots_Business_Date");

            entity.HasIndex(e => new { e.BusinessId, e.SlotDate, e.SlotTime }, "UQ_TimeSlots_UniqueSlot").IsUnique();

            entity.Property(e => e.IsBooked).HasDefaultValue(false);

            entity.HasOne(d => d.Business).WithMany(p => p.TimeSlots)
                .HasForeignKey(d => d.BusinessId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TimeSlots__Busin__440B1D61");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4C34436832");

            entity.HasIndex(e => e.Email, "IX_Users_Email").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Users__A9D10534CBB45374").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.FullName).HasMaxLength(150);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.PhoneNumber).HasMaxLength(30);
            entity.Property(e => e.ProfileImage).HasMaxLength(255);
        });

        modelBuilder.Entity<VwAvailableSlot>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_AvailableSlots");

            entity.Property(e => e.SlotId).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<VwBusinessAppointment>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_BusinessAppointments");

            entity.Property(e => e.BusinessName).HasMaxLength(150);
            entity.Property(e => e.CustomerName).HasMaxLength(150);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Status).HasMaxLength(50);
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.ServiceId);

            entity.ToTable("Service");

            entity.Property(e => e.Name)
                .HasMaxLength(200);

            entity.Property(e => e.Price)
                .HasColumnType("decimal(18,2)");

            entity.HasOne(d => d.Business)
                .WithMany(p => p.Services)
                .HasForeignKey(d => d.BusinessId);
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())");
        });

        OnModelCreatingPartial(modelBuilder);
        
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
