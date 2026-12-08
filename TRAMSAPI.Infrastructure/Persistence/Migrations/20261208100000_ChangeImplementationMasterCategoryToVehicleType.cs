using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TRAMSAPI.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ChangeImplementationMasterCategoryToVehicleType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "vehicle_category_id",
                schema: "trams",
                table: "tb_trams_implementation_master");

            migrationBuilder.AddColumn<long>(
                name: "vehicle_type_id",
                schema: "trams",
                table: "tb_trams_implementation_master",
                type: "bigint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "vehicle_type_id",
                schema: "trams",
                table: "tb_trams_implementation_master");

            migrationBuilder.AddColumn<long>(
                name: "vehicle_category_id",
                schema: "trams",
                table: "tb_trams_implementation_master",
                type: "bigint",
                nullable: true);
        }
    }
}
