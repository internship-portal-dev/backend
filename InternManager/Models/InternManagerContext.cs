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

    public virtual DbSet<InternReport> InternReports { get; set; }

    public virtual DbSet<Lecturer> Lecturers { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }

    public virtual DbSet<Report> Reports { get; set; }

    public virtual DbSet<Timesheet> Timesheets { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=intern-manager;Username=postgres;Password=159753");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasPostgresEnum("intern_status_enum", new[] { "active", "paused", "done" })
            .HasPostgresEnum("role_enum", new[] { "sinhvien", "khoa", "donvi" });

        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("account_pkey");

            entity.ToTable("account");

            entity.Property(e => e.Id)
                .HasMaxLength(9)
                .HasColumnName("id");
            entity.Property(e => e.Password).HasColumnName("password");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("department_pkey");

            entity.ToTable("department");

            entity.HasIndex(e => e.FacultyId, "department_faculty_id_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Department1)
                .HasMaxLength(50)
                .HasColumnName("department");
            entity.Property(e => e.FacultyId).HasColumnName("faculty_id");

            entity.HasOne(d => d.Faculty).WithOne(p => p.Department)
                .HasForeignKey<Department>(d => d.FacultyId)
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

            entity.HasIndex(e => e.AccountId, "intern_account_id_key").IsUnique();

            entity.HasIndex(e => new { e.AdvisorId, e.Id }, "intern_advisor_id_id_key").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(9)
                .HasColumnName("id");
            entity.Property(e => e.AccountId)
                .HasMaxLength(9)
                .HasColumnName("account_id");
            entity.Property(e => e.AdvisorId)
                .HasMaxLength(9)
                .HasColumnName("advisor_id");
            entity.Property(e => e.Avatar)
                .HasMaxLength(1024)
                .HasColumnName("avatar");
            entity.Property(e => e.Batch)
                .HasMaxLength(50)
                .HasColumnName("batch");
            entity.Property(e => e.DepartmentId).HasColumnName("department_id");
            entity.Property(e => e.FacultyId).HasColumnName("faculty_id");
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .HasColumnName("full_name");
            entity.Property(e => e.Year).HasColumnName("year");

            entity.HasOne(d => d.Account).WithOne(p => p.Intern)
                .HasForeignKey<Intern>(d => d.AccountId)
                .HasConstraintName("intern_account_id_fkey");

            entity.HasOne(d => d.Department).WithMany(p => p.Interns)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("intern_department_id_fkey");

            entity.HasOne(d => d.Faculty).WithMany(p => p.Interns)
                .HasForeignKey(d => d.FacultyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("intern_faculty_id_fkey");
        });

        modelBuilder.Entity<InternReport>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("intern_report_pkey");

            entity.ToTable("intern_report");

            entity.HasIndex(e => new { e.InternId, e.ReportId }, "intern_report_intern_id_report_id_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.InternId)
                .HasMaxLength(9)
                .HasColumnName("intern_id");
            entity.Property(e => e.ReportId).HasColumnName("report_id");

            entity.HasOne(d => d.Report).WithMany(p => p.InternReports)
                .HasForeignKey(d => d.ReportId)
                .HasConstraintName("intern_report_report_id_fkey");
        });

        modelBuilder.Entity<Lecturer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("lecturer_pkey");

            entity.ToTable("lecturer");

            entity.HasIndex(e => e.AccountId, "lecturer_account_id_key").IsUnique();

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

            entity.HasOne(d => d.Account).WithOne(p => p.Lecturer)
                .HasForeignKey<Lecturer>(d => d.AccountId)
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

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("project_pkey");

            entity.ToTable("project");

            entity.HasIndex(e => e.InternId, "project_intern_id_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.InternId)
                .HasMaxLength(9)
                .HasColumnName("intern_id");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");

            entity.HasOne(d => d.Intern).WithOne(p => p.Project)
                .HasForeignKey<Project>(d => d.InternId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("project_intern_id_fkey");
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.IdUser).HasName("refresh_token_pkey");

            entity.ToTable("refresh_token");

            entity.Property(e => e.IdUser)
                .HasMaxLength(9)
                .HasColumnName("id_user");
            entity.Property(e => e.Exp)
                .HasDefaultValueSql("(CURRENT_TIMESTAMP + '7 days'::interval)")
                .HasColumnName("exp");
            entity.Property(e => e.Value).HasColumnName("value");

            entity.HasOne(d => d.IdUserNavigation).WithOne(p => p.RefreshToken)
                .HasForeignKey<RefreshToken>(d => d.IdUser)
                .HasConstraintName("refresh_token_id_user_fkey");
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("report_pkey");

            entity.ToTable("report");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Note).HasColumnName("note");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
            entity.Property(e => e.WorkDay).HasColumnName("work_day");
        });

        modelBuilder.Entity<Timesheet>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("timesheet_pkey");

            entity.ToTable("timesheet");

            entity.HasIndex(e => new { e.InternId, e.WorkDay }, "timesheet_intern_id_work_day_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Hours).HasColumnName("hours");
            entity.Property(e => e.InternId)
                .HasMaxLength(9)
                .HasColumnName("intern_id");
            entity.Property(e => e.WorkDay).HasColumnName("work_day");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
