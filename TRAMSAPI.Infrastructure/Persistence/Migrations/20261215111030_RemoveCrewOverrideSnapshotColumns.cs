using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TRAMSAPI.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveCrewOverrideSnapshotColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_rate_overridden",
                schema: "trams",
                table: "tb_trams_job_crew_assignment");

            migrationBuilder.DropColumn(
                name: "override_reason",
                schema: "trams",
                table: "tb_trams_job_crew_assignment");

            migrationBuilder.DropColumn(
                name: "rate_applied",
                schema: "trams",
                table: "tb_trams_job_crew_assignment");

            migrationBuilder.DropColumn(
                name: "salary_basis",
                schema: "trams",
                table: "tb_trams_job_crew_assignment");

            migrationBuilder.DropColumn(
                name: "worked_units",
                schema: "trams",
                table: "tb_trams_job_crew_assignment");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_rate_overridden",
                schema: "trams",
                table: "tb_trams_job_crew_assignment",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "override_reason",
                schema: "trams",
                table: "tb_trams_job_crew_assignment",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "rate_applied",
                schema: "trams",
                table: "tb_trams_job_crew_assignment",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "salary_basis",
                schema: "trams",
                table: "tb_trams_job_crew_assignment",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "worked_units",
                schema: "trams",
                table: "tb_trams_job_crew_assignment",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 1m);
        }
    }
}
