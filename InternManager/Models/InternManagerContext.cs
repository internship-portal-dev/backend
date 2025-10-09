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
                .HasMaxLength(11)
                .HasColumnName("id");
            entity.Property(e => e.Password).HasColumnName("password");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("department_pkey");

            entity.ToTable("department");

            entity.HasIndex(e => e.Department1, "department_department_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Department1)
                .HasMaxLength(50)
                .HasColumnName("department");
            entity.Property(e => e.IdFaculty).HasColumnName("id_faculty");

            entity.HasOne(d => d.IdFacultyNavigation).WithMany(p => p.Departments)
                .HasForeignKey(d => d.IdFaculty)
                .HasConstraintName("department_id_faculty_fkey");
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
                .HasMaxLength(11)
                .HasColumnName("id");
            entity.Property(e => e.Avatar)
                .HasMaxLength(1024)
                .HasColumnName("avatar");
            entity.Property(e => e.Batch)
                .HasMaxLength(50)
                .HasColumnName("batch");
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .HasColumnName("full_name");
            entity.Property(e => e.IdDepartment).HasColumnName("id_department");
            entity.Property(e => e.IdFaculty).HasColumnName("id_faculty");
            entity.Property(e => e.IdLecturer)
                .HasMaxLength(11)
                .HasColumnName("id_lecturer");
            entity.Property(e => e.IdProject).HasColumnName("id_project");
            entity.Property(e => e.Year).HasColumnName("year");

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Intern)
                .HasForeignKey<Intern>(d => d.Id)
                .HasConstraintName("intern_id_fkey");

            entity.HasOne(d => d.IdDepartmentNavigation).WithMany(p => p.Interns)
                .HasForeignKey(d => d.IdDepartment)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("intern_id_department_fkey");

            entity.HasOne(d => d.IdFacultyNavigation).WithMany(p => p.Interns)
                .HasForeignKey(d => d.IdFaculty)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("intern_id_faculty_fkey");

            entity.HasOne(d => d.IdLecturerNavigation).WithMany(p => p.Interns)
                .HasForeignKey(d => d.IdLecturer)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("intern_id_lecturer_fkey");

            entity.HasOne(d => d.IdProjectNavigation).WithMany(p => p.Interns)
                .HasForeignKey(d => d.IdProject)
                .HasConstraintName("intern_id_project_fkey");

            entity.HasMany(d => d.IdReports).WithMany(p => p.IdInterns)
                .UsingEntity<Dictionary<string, object>>(
                    "InternReport",
                    r => r.HasOne<Report>().WithMany()
                        .HasForeignKey("IdReport")
                        .HasConstraintName("intern_report_id_report_fkey"),
                    l => l.HasOne<Intern>().WithMany()
                        .HasForeignKey("IdIntern")
                        .HasConstraintName("intern_report_id_intern_fkey"),
                    j =>
                    {
                        j.HasKey("IdIntern", "IdReport").HasName("intern_report_pkey");
                        j.ToTable("intern_report");
                        j.IndexerProperty<string>("IdIntern")
                            .HasMaxLength(11)
                            .HasColumnName("id_intern");
                        j.IndexerProperty<int>("IdReport").HasColumnName("id_report");
                    });
        });

        modelBuilder.Entity<Lecturer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("lecturer_pkey");

            entity.ToTable("lecturer");

            entity.Property(e => e.Id)
                .HasMaxLength(11)
                .HasColumnName("id");
            entity.Property(e => e.Avatar)
                .HasMaxLength(1024)
                .HasColumnName("avatar");
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .HasColumnName("full_name");
            entity.Property(e => e.IdDepartment).HasColumnName("id_department");
            entity.Property(e => e.IdFaculty).HasColumnName("id_faculty");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(13)
                .HasColumnName("phone_number");

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Lecturer)
                .HasForeignKey<Lecturer>(d => d.Id)
                .HasConstraintName("lecturer_id_fkey");

            entity.HasOne(d => d.IdDepartmentNavigation).WithMany(p => p.Lecturers)
                .HasForeignKey(d => d.IdDepartment)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("lecturer_id_department_fkey");

            entity.HasOne(d => d.IdFacultyNavigation).WithMany(p => p.Lecturers)
                .HasForeignKey(d => d.IdFaculty)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("lecturer_id_faculty_fkey");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("project_pkey");

            entity.ToTable("project");

            entity.HasIndex(e => e.Name, "project_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("refresh_token_pkey");

            entity.ToTable("refresh_token");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Exp)
                .HasDefaultValueSql("(CURRENT_TIMESTAMP + '7 days'::interval)")
                .HasColumnName("exp");
            entity.Property(e => e.IdAccount)
                .HasMaxLength(11)
                .HasColumnName("id_account");
            entity.Property(e => e.Value).HasColumnName("value");

            entity.HasOne(d => d.IdAccountNavigation).WithMany(p => p.RefreshTokens)
                .HasForeignKey(d => d.IdAccount)
                .HasConstraintName("refresh_token_id_account_fkey");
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

            entity.HasIndex(e => new { e.IdIntern, e.WorkDay }, "timesheet_id_intern_work_day_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Hours).HasColumnName("hours");
            entity.Property(e => e.IdIntern)
                .HasMaxLength(11)
                .HasColumnName("id_intern");
            entity.Property(e => e.WorkDay).HasColumnName("work_day");

            entity.HasOne(d => d.IdInternNavigation).WithMany(p => p.Timesheets)
                .HasForeignKey(d => d.IdIntern)
                .HasConstraintName("timesheet_id_intern_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
