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
    public virtual DbSet<ApplicationForm> ApplicationForms { get; set; }
    public virtual DbSet<Position> Positions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasPostgresEnum<InternStatusEnum>()
            .HasPostgresEnum<RoleEnum>()
            .HasPostgresEnum<FormStatusEnum>();

        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_account");
            entity.ToTable("account");

            entity.Property(e => e.Id)
                .HasColumnName("id")
                .UseIdentityAlwaysColumn();
            entity.Property(e => e.AccountCode)
                .HasMaxLength(11)
                .HasColumnName("account_code")
                .IsRequired();
            entity.Property(e => e.Password)
                .HasColumnType("text")
                .HasColumnName("password")
                .IsRequired();
            entity.Property(e => e.Role)
                .HasColumnName("role")
                .HasColumnType("role_enum")
                .IsRequired();
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_department");
            entity.ToTable("department");

            entity.Property(e => e.Id)
                .HasColumnName("id")
                .UseIdentityAlwaysColumn();
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name")
                .IsRequired();
            entity.Property(e => e.IdFaculty)
                .HasColumnType("smallint")
                .HasColumnName("id_faculty");

            entity.HasIndex(e => e.Name)
                .IsUnique()
                .HasDatabaseName("uq_department_name");

            entity.HasOne(d => d.IdFacultyNavigation)
                .WithMany(p => p.IdDepartmentsNavi)
                .HasForeignKey(d => d.IdFaculty)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_department_faculty");
        });

        modelBuilder.Entity<Faculty>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_faculty");
            entity.ToTable("faculty");

            entity.Property(e => e.Id)
                .HasColumnName("id")
                .UseIdentityAlwaysColumn();
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name")
                .IsRequired();

            entity.HasIndex(e => e.Name)
                .IsUnique()
                .HasDatabaseName("uq_faculty_name");
        });

        modelBuilder.Entity<Intern>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_intern");
            entity.ToTable("intern");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.StudentCode)
                .HasMaxLength(9)
                .HasColumnName("student_code")
                .IsRequired();
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .HasColumnName("full_name")
                .IsRequired();
            entity.Property(e => e.Batch)
                .HasMaxLength(50)
                .HasColumnName("batch")
                .IsRequired();
            entity.Property(e => e.Class)
                .HasMaxLength(50)
                .HasColumnName("class")
                .IsRequired();
            entity.Property(e => e.Email)
                .HasMaxLength(200)
                .HasColumnName("email")
                .IsRequired();
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(13)
                .HasColumnName("phone_number")
                .IsRequired();
            entity.Property(e => e.IdCard)
                .HasMaxLength(12)
                .HasColumnName("id_card")
                .IsRequired();
            entity.Property(e => e.Status)
                .HasColumnName("status")
                .HasColumnType("intern_status_enum")
                .IsRequired();
            entity.Property(e => e.IsFirst)
                .HasColumnName("is_first")
                .HasColumnType("boolean")
                .IsRequired();
            entity.Property(e => e.IdAccount)
                .HasColumnType("smallint")
                .HasColumnName("id_account")
                .IsRequired();
            entity.Property(e => e.IdLecturer)
                .HasColumnType("smallint")
                .HasColumnName("id_lecturer")
                .IsRequired();
            entity.Property(e => e.IdFaculty)
                .HasColumnType("smallint")
                .HasColumnName("id_faculty")
                .IsRequired();
            entity.Property(e => e.IdDepartment)
                .HasColumnType("smallint")
                .HasColumnName("id_department")
                .IsRequired();
            entity.Property(e => e.IdPosition)
                .HasColumnType("smallint")
                .HasColumnName("id_position")
                .IsRequired();
            entity.Property(e => e.IdProject)
                .HasColumnType("smallint")
                .HasColumnName("id_project");

            entity.HasOne(d => d.IdAccountNavigation)
                .WithOne(p => p.IdInternNavi)
                .HasForeignKey<Intern>(d => d.IdAccount)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_intern_account");
            entity.HasOne(d => d.IdLecturerNavigation)
                  .WithMany(p => p.IdInternsNavi)
                  .HasForeignKey(d => d.IdLecturer)
                  .OnDelete(DeleteBehavior.Restrict)
                  .HasConstraintName("fk_intern_lecturer");
            entity.HasOne(d => d.IdFacultyNavigation)
                .WithMany(p => p.IdInternsNavi)
                .HasForeignKey(d => d.IdFaculty)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_intern_faculty");
            entity.HasOne(d => d.IdDepartmentNavigation)
                .WithMany(p => p.IdInternsNavi)
                .HasForeignKey(d => d.IdDepartment)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_intern_department");
            entity.HasOne(d => d.IdPositionNavigation)
                .WithMany(p => p.IdInternsNavi)
                .HasForeignKey(d => d.IdPosition)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_intern_position");
            entity.HasOne(d => d.IdProjectNavigation)
                .WithMany(p => p.IdInternsNavi)
                .HasForeignKey(d => d.IdProject)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_intern_project");

            entity.HasIndex(e => e.IdAccount)
               .IsUnique()
               .HasDatabaseName("uq_intern_idAccount");
        });

        modelBuilder.Entity<Lecturer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_lecturer");
            entity.ToTable("lecturer");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.LecturerCode)
                .HasMaxLength(11)
                .HasColumnName("lecturer_code")
                .IsRequired();
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .HasColumnName("full_name")
                .IsRequired();
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(13)
                .HasColumnName("phone_number")
                .IsRequired();
            entity.Property(e => e.IdAccount)
                .HasColumnType("smallint")
                .HasColumnName("id_account")
                .IsRequired();
            entity.Property(e => e.IdFaculty)
                .HasColumnType("smallint")
                .HasColumnName("id_faculty");
            entity.Property(e => e.IdDepartment)
                .HasColumnType("smallint")
                .HasColumnName("id_department")
                .IsRequired();

            entity.HasOne(d => d.IdAccountNavigation)
                .WithOne(p => p.IdLecturerNavi)
                .HasForeignKey<Lecturer>(d => d.IdAccount)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_lecturer_account");
            entity.HasOne(d => d.IdDepartmentNavigation)
                .WithMany(p => p.IdLecturersNavi)
                .HasForeignKey(d => d.IdDepartment)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_lecturer_department");
            entity.HasOne(d => d.IdFacultyNavigation)
                .WithMany(p => p.IdLecturersNavi)
                .HasForeignKey(d => d.IdFaculty)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_lecturer_faculty");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_project");
            entity.ToTable("project");

            entity.Property(e => e.Id)
                .HasColumnName("id")
                .UseIdentityAlwaysColumn();
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name")
                .IsRequired();

            entity.HasIndex(e => e.Name)
                .IsUnique()
                .HasDatabaseName("uq_project_name");
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_refresh_token");
            entity.ToTable("refresh_token");

            entity.Property(e => e.Id)
                .HasColumnName("id")
                .UseIdentityAlwaysColumn();
            entity.Property(e => e.Value)
                .HasColumnType("text")
                .HasColumnName("value")
                .IsRequired();
            entity.Property(e => e.Exp)
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("(CURRENT_TIMESTAMP + interval '7 days')")
                .HasColumnName("exp");
            entity.Property(e => e.IdAccount)
                .HasMaxLength(11)
                .HasColumnName("id_account")
                .IsRequired();

            entity.HasOne(d => d.AccountNavi)
                .WithMany(p => p.IdRefreshTokensNavi)
                .HasForeignKey(d => d.IdAccount)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_refresh_token_account");
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_report");
            entity.ToTable("report");

            entity.Property(e => e.Id)
                .HasColumnName("id")
                .UseIdentityAlwaysColumn();
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title")
                .IsRequired();
            entity.Property(e => e.Note)
                .HasColumnType("text")
                .HasColumnName("note")
                .IsRequired();
            entity.Property(e => e.WorkDay)
                .HasColumnType("date")
                .HasColumnName("work_day")
                .IsRequired();

            entity.HasMany(d => d.IdInternsNavi)
                .WithMany(p => p.IdReportsNavi)
                .UsingEntity<Dictionary<string, object>>(
                    "intern_report",
                    r => r.HasOne<Intern>().WithMany()
                        .HasForeignKey("IdIntern")
                        .HasConstraintName("fk_intern_report_intern"),
                    l => l.HasOne<Report>().WithMany()
                        .HasForeignKey("IdReport")
                        .OnDelete(DeleteBehavior.Cascade)
                        .HasConstraintName("fk_intern_report_report"),
                    j =>
                    {
                        j.HasKey("IdIntern", "IdReport").HasName("pk_intern_report");
                        j.ToTable("intern_report");
                        j.IndexerProperty<short>("IdIntern")
                            .HasMaxLength(11)
                            .HasColumnName("id_intern");
                        j.IndexerProperty<short>("IdReport")
                            .HasColumnName("id_report");
                });
        });

        modelBuilder.Entity<Timesheet>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_timesheet");
            entity.ToTable("timesheet", p =>
            {
                p.HasCheckConstraint("ck_timesheet_hours", "hours > 0 AND hours < 9");
                p.HasCheckConstraint("ck_timesheet_workday", "work_day <= CURRENT_DATE");
            });

            entity.Property(e => e.Id)
                .HasColumnName("id")
                .UseIdentityAlwaysColumn();
            entity.Property(e => e.Hours)
                .HasColumnType("smallint")
                .HasColumnName("hours")
                .IsRequired();
            entity.Property(e => e.WorkDay)
                .HasColumnType("date")
                .HasColumnName("work_day")
                .IsRequired();
            entity.Property(e => e.IdIntern)
                .HasMaxLength(11)
                .HasColumnName("id_intern")
                .IsRequired();

            entity.HasIndex(e => new { e.IdIntern, e.WorkDay })
                .IsUnique()
                .HasDatabaseName("uq_timesheet_intern_workday");

            entity.HasOne(d => d.IdInternNavigation)
                .WithMany(p => p.IdTimesheetsNavi)
                .HasForeignKey(d => d.IdIntern)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_timesheet_intern");
        });

        modelBuilder.Entity<ApplicationForm>(o =>
        {
            o.ToTable("application_form", p =>
            {
                p.HasCheckConstraint("ck_application_form_email_format", "email ~* '^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\\.[A-Za-z]{2,}$'");
            });

            o.HasKey(e => e.Id).HasName("pk_application_form");

            o.Property(e => e.Id)
                .HasColumnName("id")
                .UseIdentityAlwaysColumn();
            o.Property(e => e.FullName)
                .HasMaxLength(200)
                .HasColumnName("full_name")
                .IsRequired();
            o.Property(e => e.StudentCode)
                .HasMaxLength(9)
                .HasColumnName("student_code")
                .IsRequired();
            o.Property(e => e.Class)
                .HasMaxLength(50)
                .HasColumnName("class")
                .IsRequired();
            o.Property(e => e.Email)
                .HasMaxLength(200)
                .HasColumnName("email")
                .IsRequired();
            o.Property(e => e.PhoneNumber)
                .HasMaxLength(13)
                .HasColumnName("phone_number")
                .IsRequired();
            o.Property(e => e.IdCard)
                .HasMaxLength(12)
                .HasColumnName("id_card")
                .IsRequired();
            o.Property(e => e.IsFirst)
                .HasColumnName("is_first")
                .HasColumnType("boolean")
                .IsRequired();

            o.Property(e => e.IdFaculty)
                .HasColumnName("id_faculty")
                .HasColumnType("smallint")
                .IsRequired();
            o.Property(e => e.IdDepartment)
                .HasColumnName("id_department")
                .HasColumnType("smallint")
                .IsRequired();
            o.Property(e => e.IdPosition)
                .HasColumnName("id_position")
                .HasColumnType("smallint")
                .IsRequired();

            o.Property(e => e.Status)
                .HasColumnName("status")
                .HasColumnType("form_status_enum")
                .IsRequired();
            o.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("NOW()")
                .IsRequired();

            o.HasIndex(e => e.StudentCode)
                .IsUnique()
                .HasDatabaseName("uq_application_form_student_code");
            o.HasIndex(e => e.PhoneNumber)
                .IsUnique()
                .HasDatabaseName("uq_application_form_phone_number");
            o.HasIndex(e => e.Email)
                .IsUnique()
                .HasDatabaseName("uq_application_form_email");
            o.HasIndex(e => e.IdCard)
                .IsUnique()
                .HasDatabaseName("uq_application_form_id_card");

            o.HasOne(e => e.IdFacultyNavi)
                .WithMany()
                .HasForeignKey(e => e.IdFaculty)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_application_form_faculty");

            o.HasOne(e => e.IdDepartmentNavi)
                .WithMany()
                .HasForeignKey(e => e.IdDepartment)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_application_form_department");

            o.HasOne(e => e.IdPositionNavi)
                .WithMany()
                .HasForeignKey(e => e.IdPosition)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_application_form_position");
        });

        modelBuilder.Entity<Position>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_position");

            entity.ToTable("position");

            entity.Property(e => e.Id)
                .HasColumnName("id")
                .UseIdentityAlwaysColumn();
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name")
                .IsRequired();
            entity.Property(e => e.IdDepartment)
                .HasColumnType("smallint")
                .HasColumnName("id_department")
                .IsRequired();

            entity.HasOne(d => d.IdDepartmentNavi)
                .WithMany(p => p.IdPositionsNavi)
                .HasForeignKey(d => d.IdDepartment)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_position_department");
        });

        OnModelCreatingPartial(modelBuilder);
    }
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
