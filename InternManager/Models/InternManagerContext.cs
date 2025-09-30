using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace InternManager.Models;

public partial class InternManagerContext : DbContext
{
    public InternManagerContext()
    {
    }

    public InternManagerContext(DbContextOptions<InternManagerContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Faculty> Faculties { get; set; }

    public virtual DbSet<Intern> Interns { get; set; }

    public virtual DbSet<Lecturer> Lecturers { get; set; }

    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }

    public virtual DbSet<Seminar> Seminars { get; set; }

    public virtual DbSet<Timesheet> Timesheets { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresEnum<InternStatusEnum>("intern_status_enum");
        modelBuilder.HasPostgresEnum<RoleEnum>("role_enum");

        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("account_pkey");

            entity.ToTable("account");

            entity.Property(e => e.Id)
                .HasMaxLength(9)
                .HasColumnName("id");
            entity.Property(e => e.Password).HasColumnName("password");

            entity.Property(e => e.Role)
                .HasColumnName("role");

        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("department_pkey");

            entity.ToTable("department");

            entity.HasIndex(e => new { e.FacultyId, e.Department1 }, "department_faculty_id_department_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Department1)
                .HasMaxLength(50)
                .HasColumnName("department");
            entity.Property(e => e.FacultyId).HasColumnName("faculty_id");

            entity.HasOne(d => d.Faculty).WithMany(p => p.Departments)
                .HasForeignKey(d => d.FacultyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("department_faculty_id_fkey");
        });

        modelBuilder.Entity<Faculty>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("faculty_pkey");

            entity.ToTable("faculty");

            entity.HasIndex(e => e.Faculty1, "faculty_faculty_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Faculty1)
                .HasMaxLength(50)
                .HasColumnName("faculty");
        });

        modelBuilder.Entity<Intern>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("intern_pkey");

            entity.ToTable("intern");

            entity.Property(e => e.Id)
                .HasMaxLength(9)
                .HasColumnName("id");
            entity.Property(e => e.AccountId)
                .HasMaxLength(9)
                .HasColumnName("account_id");
            entity.Property(e => e.Avatar)
                .HasMaxLength(1024)
                .HasColumnName("avatar");
            entity.Property(e => e.Batch).HasColumnName("batch");
            entity.Property(e => e.DepartmentId).HasColumnName("department_id");
            entity.Property(e => e.FacultyId).HasColumnName("faculty_id");
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .HasColumnName("full_name");
            entity.Property(e => e.Project)
                .HasMaxLength(100)
                .HasColumnName("project");
            entity.Property(e => e.Year).HasColumnName("year");

            entity.HasOne(d => d.Account).WithMany(p => p.Interns)
                .HasForeignKey(d => d.AccountId)
                .HasConstraintName("intern_account_id_fkey");

            entity.HasOne(d => d.Department).WithMany(p => p.Interns)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("intern_department_id_fkey");

            entity.HasOne(d => d.Faculty).WithMany(p => p.Interns)
                .HasForeignKey(d => d.FacultyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("intern_faculty_id_fkey");

            entity.Property(e => e.Status)
                .HasColumnName("status");
        });

        modelBuilder.Entity<Lecturer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("lecturer_pkey");

            entity.ToTable("lecturer");

            entity.Property(e => e.Id)
                .HasMaxLength(9)
                .HasColumnName("id");
            entity.Property(e => e.AccountId)
                .HasMaxLength(9)
                .HasColumnName("account_id");
            entity.Property(e => e.Avatar)
                .HasMaxLength(1024)
                .HasColumnName("avatar");
            entity.Property(e => e.DepartmentId).HasColumnName("department_id");
            entity.Property(e => e.FacultyId).HasColumnName("faculty_id");
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .HasColumnName("full_name");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(13)
                .HasColumnName("phone_number");

            entity.HasOne(d => d.Account).WithMany(p => p.Lecturers)
                .HasForeignKey(d => d.AccountId)
                .HasConstraintName("lecturer_account_id_fkey");

            entity.HasOne(d => d.Department).WithMany(p => p.Lecturers)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("lecturer_department_id_fkey");

            entity.HasOne(d => d.Faculty).WithMany(p => p.Lecturers)
                .HasForeignKey(d => d.FacultyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("lecturer_faculty_id_fkey");
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("refresh_token_pkey");

            entity.ToTable("refresh_token");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AccountId)
                .HasMaxLength(9)
                .HasColumnName("account_id");
            entity.Property(e => e.Exp)
                .HasDefaultValueSql("(CURRENT_TIMESTAMP + '7 days'::interval)")
                .HasColumnName("exp");
            entity.Property(e => e.RefreshToken1).HasColumnName("refresh_token");

            entity.HasOne(d => d.Account).WithMany(p => p.RefreshTokens)
                .HasForeignKey(d => d.AccountId)
                .HasConstraintName("refresh_token_account_id_fkey");

            entity.Property(e => e.Role)
                .HasColumnName("role");
        });

        modelBuilder.Entity<Seminar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("seminar_pkey");

            entity.ToTable("seminar");

            entity.HasIndex(e => new { e.AccountId, e.WorkDay }, "seminar_account_id_work_day_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AccountId)
                .HasMaxLength(9)
                .HasColumnName("account_id");
            entity.Property(e => e.Note).HasColumnName("note");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
            entity.Property(e => e.WorkDay).HasColumnName("work_day");

            entity.HasOne(d => d.Account).WithMany(p => p.Seminars)
                .HasForeignKey(d => d.AccountId)
                .HasConstraintName("seminar_account_id_fkey");
        });

        modelBuilder.Entity<Timesheet>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("timesheet_pkey");

            entity.ToTable("timesheet");

            entity.HasIndex(e => new { e.AccountId, e.WorkDay }, "timesheet_account_id_work_day_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AccountId)
                .HasMaxLength(9)
                .HasColumnName("account_id");
            entity.Property(e => e.Hours).HasColumnName("hours");
            entity.Property(e => e.WorkDay).HasColumnName("work_day");

            entity.HasOne(d => d.Account).WithMany(p => p.Timesheets)
                .HasForeignKey(d => d.AccountId)
                .HasConstraintName("timesheet_account_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}