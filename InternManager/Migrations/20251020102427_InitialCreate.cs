using System;
using InternManager.Models;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace InternManager.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:intern_status_enum", "active,paused,done")
                .Annotation("Npgsql:Enum:role_enum", "sinhvien,khoa,donvi");

            migrationBuilder.CreateTable(
                name: "account",
                columns: table => new
                {
                    id = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false),
                    password = table.Column<string>(type: "text", nullable: false),
                    Role = table.Column<RoleEnum>(type: "role_enum", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("account_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "faculty",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    faculty = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("faculty_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "project",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("project_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "report",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    note = table.Column<string>(type: "text", nullable: false),
                    work_day = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("report_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "refresh_token",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_account = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false),
                    value = table.Column<string>(type: "text", nullable: false),
                    exp = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, defaultValueSql: "(CURRENT_TIMESTAMP + '7 days'::interval)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("refresh_token_pkey", x => x.id);
                    table.ForeignKey(
                        name: "refresh_token_id_account_fkey",
                        column: x => x.id_account,
                        principalTable: "account",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "department",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    department = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    id_faculty = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("department_pkey", x => x.id);
                    table.ForeignKey(
                        name: "department_id_faculty_fkey",
                        column: x => x.id_faculty,
                        principalTable: "faculty",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "lecturer",
                columns: table => new
                {
                    id = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false),
                    full_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    avatar = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                    phone_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    id_faculty = table.Column<int>(type: "integer", nullable: false),
                    id_department = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("lecturer_pkey", x => x.id);
                    table.ForeignKey(
                        name: "lecturer_id_department_fkey",
                        column: x => x.id_department,
                        principalTable: "department",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "lecturer_id_faculty_fkey",
                        column: x => x.id_faculty,
                        principalTable: "faculty",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "lecturer_id_fkey",
                        column: x => x.id,
                        principalTable: "account",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "intern",
                columns: table => new
                {
                    id = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false),
                    full_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    avatar = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                    year = table.Column<int>(type: "integer", nullable: false),
                    batch = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Status = table.Column<InternStatusEnum>(type: "intern_status_enum", nullable: false),
                    id_lecturer = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false),
                    id_faculty = table.Column<int>(type: "integer", nullable: false),
                    id_department = table.Column<int>(type: "integer", nullable: false),
                    id_project = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("intern_pkey", x => x.id);
                    table.ForeignKey(
                        name: "intern_id_department_fkey",
                        column: x => x.id_department,
                        principalTable: "department",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "intern_id_faculty_fkey",
                        column: x => x.id_faculty,
                        principalTable: "faculty",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "intern_id_fkey",
                        column: x => x.id,
                        principalTable: "account",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "intern_id_lecturer_fkey",
                        column: x => x.id_lecturer,
                        principalTable: "lecturer",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "intern_id_project_fkey",
                        column: x => x.id_project,
                        principalTable: "project",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "intern_report",
                columns: table => new
                {
                    id_intern = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false),
                    id_report = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("intern_report_pkey", x => new { x.id_intern, x.id_report });
                    table.ForeignKey(
                        name: "intern_report_id_intern_fkey",
                        column: x => x.id_intern,
                        principalTable: "intern",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "intern_report_id_report_fkey",
                        column: x => x.id_report,
                        principalTable: "report",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "timesheet",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_intern = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false),
                    hours = table.Column<int>(type: "integer", nullable: false),
                    work_day = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("timesheet_pkey", x => x.id);
                    table.ForeignKey(
                        name: "timesheet_id_intern_fkey",
                        column: x => x.id_intern,
                        principalTable: "intern",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "department_department_key",
                table: "department",
                column: "department",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_department_id_faculty",
                table: "department",
                column: "id_faculty");

            migrationBuilder.CreateIndex(
                name: "faculty_faculty_key",
                table: "faculty",
                column: "faculty",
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
                name: "IX_intern_id_project",
                table: "intern",
                column: "id_project");

            migrationBuilder.CreateIndex(
                name: "IX_intern_report_id_report",
                table: "intern_report",
                column: "id_report");

            migrationBuilder.CreateIndex(
                name: "IX_lecturer_id_department",
                table: "lecturer",
                column: "id_department");

            migrationBuilder.CreateIndex(
                name: "IX_lecturer_id_faculty",
                table: "lecturer",
                column: "id_faculty");

            migrationBuilder.CreateIndex(
                name: "project_name_key",
                table: "project",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_refresh_token_id_account",
                table: "refresh_token",
                column: "id_account");

            migrationBuilder.CreateIndex(
                name: "timesheet_id_intern_work_day_key",
                table: "timesheet",
                columns: new[] { "id_intern", "work_day" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                name: "project");

            migrationBuilder.DropTable(
                name: "department");

            migrationBuilder.DropTable(
                name: "account");

            migrationBuilder.DropTable(
                name: "faculty");
        }
    }
}
