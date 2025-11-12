using System;
using InternManager.Models;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace InternManager.Migrations
{
    /// <inheritdoc />
    public partial class a : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:form_status_enum", "pending,approve_faculty,approve,reject")
                .Annotation("Npgsql:Enum:intern_status_enum", "active,paused,done")
                .Annotation("Npgsql:Enum:role_enum", "sinhvien,giamsat,khoa,donvi,admin");

            migrationBuilder.CreateTable(
                name: "account",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    account_code = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false),
                    password = table.Column<string>(type: "text", nullable: false),
                    role = table.Column<RoleEnum>(type: "role_enum", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_account", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "faculty",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_faculty", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "project",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_project", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "report",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    note = table.Column<string>(type: "text", nullable: false),
                    work_day = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "refresh_token",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    value = table.Column<string>(type: "text", nullable: false),
                    exp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "(CURRENT_TIMESTAMP + interval '7 days')"),
                    id_account = table.Column<short>(type: "smallint", maxLength: 11, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_refresh_token", x => x.id);
                    table.ForeignKey(
                        name: "fk_refresh_token_account",
                        column: x => x.id_account,
                        principalTable: "account",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "department",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    id_faculty = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_department", x => x.id);
                    table.ForeignKey(
                        name: "fk_department_faculty",
                        column: x => x.id_faculty,
                        principalTable: "faculty",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "lecturer",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    lecturer_code = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false),
                    full_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    phone_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    id_account = table.Column<short>(type: "smallint", nullable: false),
                    id_faculty = table.Column<short>(type: "smallint", nullable: false),
                    id_department = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_lecturer", x => x.id);
                    table.ForeignKey(
                        name: "fk_lecturer_account",
                        column: x => x.id_account,
                        principalTable: "account",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_lecturer_department",
                        column: x => x.id_department,
                        principalTable: "department",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_lecturer_faculty",
                        column: x => x.id_faculty,
                        principalTable: "faculty",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "position",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    id_department = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_position", x => x.id);
                    table.ForeignKey(
                        name: "fk_position_department",
                        column: x => x.id_department,
                        principalTable: "department",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "application_form",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    student_code = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: false),
                    full_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    @class = table.Column<string>(name: "class", type: "character varying(50)", maxLength: 50, nullable: false),
                    email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    phone_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    id_card = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    id_faculty = table.Column<short>(type: "smallint", nullable: false),
                    id_department = table.Column<short>(type: "smallint", nullable: false),
                    id_position = table.Column<short>(type: "smallint", nullable: false),
                    is_first = table.Column<bool>(type: "boolean", nullable: false),
                    status = table.Column<FormStatusEnum>(type: "form_status_enum", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_application_form", x => x.id);
                    table.CheckConstraint("ck_application_form_email_format", "email ~* '^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\\.[A-Za-z]{2,}$'");
                    table.ForeignKey(
                        name: "fk_application_form_department",
                        column: x => x.id_department,
                        principalTable: "department",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_application_form_faculty",
                        column: x => x.id_faculty,
                        principalTable: "faculty",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_application_form_position",
                        column: x => x.id_position,
                        principalTable: "position",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "intern",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    student_code = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: false),
                    full_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    batch = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    @class = table.Column<string>(name: "class", type: "character varying(50)", maxLength: 50, nullable: false),
                    email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    phone_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    id_card = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    status = table.Column<InternStatusEnum>(type: "intern_status_enum", nullable: false),
                    is_first = table.Column<bool>(type: "boolean", nullable: false),
                    id_account = table.Column<short>(type: "smallint", nullable: false),
                    id_lecturer = table.Column<short>(type: "smallint", nullable: false),
                    id_faculty = table.Column<short>(type: "smallint", nullable: false),
                    id_department = table.Column<short>(type: "smallint", nullable: false),
                    id_position = table.Column<short>(type: "smallint", nullable: false),
                    id_project = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_intern", x => x.id);
                    table.ForeignKey(
                        name: "fk_intern_account",
                        column: x => x.id_account,
                        principalTable: "account",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_intern_department",
                        column: x => x.id_department,
                        principalTable: "department",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_intern_faculty",
                        column: x => x.id_faculty,
                        principalTable: "faculty",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_intern_lecturer",
                        column: x => x.id_lecturer,
                        principalTable: "lecturer",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_intern_position",
                        column: x => x.id_position,
                        principalTable: "position",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_intern_project",
                        column: x => x.id_project,
                        principalTable: "project",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "intern_report",
                columns: table => new
                {
                    id_intern = table.Column<short>(type: "smallint", maxLength: 11, nullable: false),
                    id_report = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_intern_report", x => new { x.id_intern, x.id_report });
                    table.ForeignKey(
                        name: "fk_intern_report_intern",
                        column: x => x.id_intern,
                        principalTable: "intern",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_intern_report_report",
                        column: x => x.id_report,
                        principalTable: "report",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "timesheet",
                columns: table => new
                {
                    id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    hours = table.Column<short>(type: "smallint", nullable: false),
                    work_day = table.Column<DateOnly>(type: "date", nullable: false),
                    id_intern = table.Column<short>(type: "smallint", maxLength: 11, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_timesheet", x => x.id);
                    table.CheckConstraint("ck_timesheet_hours", "hours > 0 AND hours < 9");
                    table.CheckConstraint("ck_timesheet_workday", "work_day <= CURRENT_DATE");
                    table.ForeignKey(
                        name: "fk_timesheet_intern",
                        column: x => x.id_intern,
                        principalTable: "intern",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_application_form_id_department",
                table: "application_form",
                column: "id_department");

            migrationBuilder.CreateIndex(
                name: "IX_application_form_id_faculty",
                table: "application_form",
                column: "id_faculty");

            migrationBuilder.CreateIndex(
                name: "IX_application_form_id_position",
                table: "application_form",
                column: "id_position");

            migrationBuilder.CreateIndex(
                name: "uq_application_form_email",
                table: "application_form",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_application_form_id_card",
                table: "application_form",
                column: "id_card",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_application_form_phone_number",
                table: "application_form",
                column: "phone_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_application_form_student_code",
                table: "application_form",
                column: "student_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_department_id_faculty",
                table: "department",
                column: "id_faculty");

            migrationBuilder.CreateIndex(
                name: "uq_department_name",
                table: "department",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_faculty_name",
                table: "faculty",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_intern_id_department",
                table: "intern",
                column: "id_department");

            migrationBuilder.CreateIndex(
                name: "IX_intern_id_faculty",
                table: "intern",
                column: "id_faculty");

            migrationBuilder.CreateIndex(
                name: "IX_intern_id_lecturer",
                table: "intern",
                column: "id_lecturer");

            migrationBuilder.CreateIndex(
                name: "IX_intern_id_position",
                table: "intern",
                column: "id_position");

            migrationBuilder.CreateIndex(
                name: "IX_intern_id_project",
                table: "intern",
                column: "id_project");

            migrationBuilder.CreateIndex(
                name: "uq_intern_idAccount",
                table: "intern",
                column: "id_account",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_intern_report_id_report",
                table: "intern_report",
                column: "id_report");

            migrationBuilder.CreateIndex(
                name: "IX_lecturer_id_account",
                table: "lecturer",
                column: "id_account",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_lecturer_id_department",
                table: "lecturer",
                column: "id_department");

            migrationBuilder.CreateIndex(
                name: "IX_lecturer_id_faculty",
                table: "lecturer",
                column: "id_faculty");

            migrationBuilder.CreateIndex(
                name: "IX_position_id_department",
                table: "position",
                column: "id_department");

            migrationBuilder.CreateIndex(
                name: "uq_project_name",
                table: "project",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_refresh_token_id_account",
                table: "refresh_token",
                column: "id_account");

            migrationBuilder.CreateIndex(
                name: "uq_timesheet_intern_workday",
                table: "timesheet",
                columns: new[] { "id_intern", "work_day" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "application_form");

            migrationBuilder.DropTable(
                name: "intern_report");

            migrationBuilder.DropTable(
                name: "refresh_token");

            migrationBuilder.DropTable(
                name: "timesheet");

            migrationBuilder.DropTable(
                name: "report");

            migrationBuilder.DropTable(
                name: "intern");

            migrationBuilder.DropTable(
                name: "lecturer");

            migrationBuilder.DropTable(
                name: "position");

            migrationBuilder.DropTable(
                name: "project");

            migrationBuilder.DropTable(
                name: "account");

            migrationBuilder.DropTable(
                name: "department");

            migrationBuilder.DropTable(
                name: "faculty");
        }
    }
}
