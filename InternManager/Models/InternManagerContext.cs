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
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasPostgresEnum<InternStatusEnum>()
            .HasPostgresEnum<RoleEnum>();

        //modelBuilder.Entity<Account>(entity =>
        //{
        //    entity.HasKey(e => e.Id).HasName("pk_account");
            
        //    entity.ToTable("account");

        //    entity.Property(e => e.Id)
        //        .HasColumnName("id")
        //        .UseSerialColumn();
        //    entity.Property(e => e.AccountCode)
        //        .HasMaxLength(11)
        //        .HasColumnName("account_code")
        //        .IsRequired();
        //    entity.Property(e => e.Password)
        //        .HasColumnType("text")
        //        .HasColumnName("password")
        //        .IsRequired();
        //    entity.Property(e => e.Role)
        //        .HasColumnName("role")
        //        .HasColumnType("role_enum")
        //        .IsRequired();
        //});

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

        //modelBuilder.Entity<RefreshToken>(o =>
        //{
        //    o.ToTable("refresh_token");

        //    o.HasKey(e => e.Id).HasName("pk_refresh_token");

        //    o.Property(e => e.Id).HasColumnName("id").UseSerialColumn();
        //    o.Property(e => e.Value).HasColumnName("value").HasColumnType("text");
        //    o.Property(e => e.Exp).HasDefaultValueSql("(CURRENT_TIMESTAMP + '7 days'::interval)")
        //        .HasColumnName("exp");
        //    o.Property(e => e.IdAccount).HasMaxLength(11).HasColumnName("id_account");

        //    o.HasOne(d => d.Account).WithMany(p => p.RefreshTokens).HasForeignKey(d => d.IdAccount)
        //        .HasConstraintName("fk_refresh_token_id_account");
        //});

        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_report");

            entity.ToTable("report");

            entity.Property(e => e.Id).HasColumnName("id").UseSerialColumn();
            entity.Property(e => e.Title)
                   .HasMaxLength(200)
                   .HasColumnName("title").IsRequired();
            entity.Property(e => e.Note).HasColumnName("text").IsRequired();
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

        //modelBuilder.Entity<ApplicationForm>(o =>
        //{
        //    o.ToTable("application_form", p =>
        //    {
        //        p.HasCheckConstraint("ck_application_form_email_format", "email ~* '^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\\.[A-Za-z]{2,}$'");
        //    });

        //    o.HasKey(e => e.Id).HasName("pk_application_form");

        //    o.Property(e => e.Id).HasColumnName("id").UseSerialColumn();
        //    o.Property(e => e.StudentCode).HasMaxLength(9).HasColumnName("student_code").IsRequired();
        //    o.Property(e => e.FullName).HasMaxLength(200).HasColumnName("full_name").IsRequired();
        //    o.Property(e => e.Class).HasMaxLength(50).HasColumnName("class").IsRequired();
        //    o.Property(e => e.Email).HasMaxLength(200).HasColumnName("email").IsRequired();
        //    o.Property(e => e.PhoneNumber).HasMaxLength(13).HasColumnName("phone_number").IsRequired();
        //    o.Property(e => e.IdCard).HasMaxLength(100).HasColumnName("id_card").IsRequired();
        //    o.Property(e => e.Faculty).HasMaxLength(100).HasColumnName("faculty").IsRequired();
        //    o.Property(e => e.Position).HasMaxLength(100).HasColumnName("position").IsRequired();
        //    o.Property(e => e.InternshipAttempt).HasColumnName("internship_attempt").HasColumnType("bit").IsRequired();

        //    o.HasIndex(e => e.StudentCode).IsUnique().HasDatabaseName("uq_application_form_student_code");
        //    o.HasIndex(e => e.PhoneNumber).IsUnique().HasDatabaseName("uq_application_form_phone_number");
        //    o.HasIndex(e => e.Email).IsUnique().HasDatabaseName("uq_application_form_email");
        //    o.HasIndex(e => e.IdCard).IsUnique().HasDatabaseName("uq_application_form_id_card");
        //});

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
