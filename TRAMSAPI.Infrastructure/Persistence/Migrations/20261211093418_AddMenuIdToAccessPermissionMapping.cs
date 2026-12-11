using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TRAMSAPI.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMenuIdToAccessPermissionMapping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "vehicle_id",
                schema: "trams",
                table: "tb_trams_vehicle_maintenance_record",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "vehicle_id",
                schema: "trams",
                table: "tb_trams_job",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddColumn<long>(
                name: "menu_id",
                schema: "trams",
                table: "tb_trams_access_permission_mapping",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tb_trams_access_permission_mapping_menu_id",
                schema: "trams",
                table: "tb_trams_access_permission_mapping",
                column: "menu_id");

            migrationBuilder.AddForeignKey(
                name: "FK_tb_trams_access_permission_mapping_tb_trams_menu_master_men~",
                schema: "trams",
                table: "tb_trams_access_permission_mapping",
                column: "menu_id",
                principalSchema: "trams",
                principalTable: "tb_trams_menu_master",
                principalColumn: "menu_id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tb_trams_access_permission_mapping_tb_trams_menu_master_men~",
                schema: "trams",
                table: "tb_trams_access_permission_mapping");

            migrationBuilder.DropIndex(
                name: "IX_tb_trams_access_permission_mapping_menu_id",
                schema: "trams",
                table: "tb_trams_access_permission_mapping");

            migrationBuilder.DropColumn(
                name: "menu_id",
                schema: "trams",
                table: "tb_trams_access_permission_mapping");

            migrationBuilder.AlterColumn<long>(
                name: "vehicle_id",
                schema: "trams",
                table: "tb_trams_vehicle_maintenance_record",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<long>(
                name: "vehicle_id",
                schema: "trams",
                table: "tb_trams_job",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");
        }
    }
}
