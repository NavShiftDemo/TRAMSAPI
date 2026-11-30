using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TRAMSAPI.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSoftDeleteAndSystemRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tb_trams_role_tb_trams_tenant_master_tenant_id",
                schema: "trams",
                table: "tb_trams_role");

            migrationBuilder.DropIndex(
                name: "IX_tb_trams_tenant_master_tenant_code",
                schema: "trams",
                table: "tb_trams_tenant_master");

            migrationBuilder.DropIndex(
                name: "IX_tb_trams_role_tenant_id_role_name",
                schema: "trams",
                table: "tb_trams_role");

            migrationBuilder.DropIndex(
                name: "IX_tb_trams_menu_master_menu_key",
                schema: "trams",
                table: "tb_trams_menu_master");

            migrationBuilder.DropIndex(
                name: "IX_tb_trams_driver_operator_detail_tenant_id_user_id",
                schema: "trams",
                table: "tb_trams_driver_operator_detail");

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_vehicle_type",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_vehicle_maintenance_record",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_vehicle_category",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_vehicle_brand",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_vehicle",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_user_role_mapping",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_user",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_tenant_master",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_salary_config",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_role",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_system_role",
                schema: "trams",
                table: "tb_trams_role",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_rate_card",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_menu_master",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_menu_action_mapping",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_maintenance_type",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_job_payment",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_job",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_implementation_master",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_implement_asset",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_fuel_type",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_expense_category",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_expense",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_driver_operator_detail",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_amount_tally",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_additional_job",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_action_master",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_account_number",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_access_permission_mapping",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                schema: "trams",
                table: "tb_trams_role",
                keyColumn: "role_id",
                keyValue: 1L,
                columns: new[] { "is_system_role", "tenant_id" },
                values: new object[] { true, 0L });

            // Mark any existing tenant Owner roles as system roles to match TenantRegistrationService
            migrationBuilder.Sql(@"UPDATE trams.tb_trams_role SET is_system_role = true WHERE LOWER(role_name) = 'owner';");

            migrationBuilder.CreateIndex(
                name: "IX_tb_trams_tenant_master_tenant_code",
                schema: "trams",
                table: "tb_trams_tenant_master",
                column: "tenant_code",
                unique: true,
                filter: "is_delete = false");

            migrationBuilder.CreateIndex(
                name: "IX_tb_trams_role_tenant_id_role_name",
                schema: "trams",
                table: "tb_trams_role",
                columns: new[] { "tenant_id", "role_name" },
                unique: true,
                filter: "is_delete = false");

            migrationBuilder.CreateIndex(
                name: "IX_tb_trams_menu_master_menu_key",
                schema: "trams",
                table: "tb_trams_menu_master",
                column: "menu_key",
                unique: true,
                filter: "is_delete = false");

            migrationBuilder.CreateIndex(
                name: "IX_tb_trams_driver_operator_detail_tenant_id_user_id",
                schema: "trams",
                table: "tb_trams_driver_operator_detail",
                columns: new[] { "tenant_id", "user_id" },
                unique: true,
                filter: "is_delete = false");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_tb_trams_tenant_master_tenant_code",
                schema: "trams",
                table: "tb_trams_tenant_master");

            migrationBuilder.DropIndex(
                name: "IX_tb_trams_role_tenant_id_role_name",
                schema: "trams",
                table: "tb_trams_role");

            migrationBuilder.DropIndex(
                name: "IX_tb_trams_menu_master_menu_key",
                schema: "trams",
                table: "tb_trams_menu_master");

            migrationBuilder.DropIndex(
                name: "IX_tb_trams_driver_operator_detail_tenant_id_user_id",
                schema: "trams",
                table: "tb_trams_driver_operator_detail");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_vehicle_type");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_vehicle_maintenance_record");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_vehicle_category");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_vehicle_brand");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_vehicle");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_user_role_mapping");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_user");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_tenant_master");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_salary_config");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_role");

            migrationBuilder.DropColumn(
                name: "is_system_role",
                schema: "trams",
                table: "tb_trams_role");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_rate_card");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_menu_master");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_menu_action_mapping");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_maintenance_type");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_job_payment");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_job");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_implementation_master");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_implement_asset");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_fuel_type");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_expense_category");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_expense");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_driver_operator_detail");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_amount_tally");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_additional_job");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_action_master");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_account_number");

            migrationBuilder.DropColumn(
                name: "is_delete",
                schema: "trams",
                table: "tb_trams_access_permission_mapping");

            migrationBuilder.UpdateData(
                schema: "trams",
                table: "tb_trams_role",
                keyColumn: "role_id",
                keyValue: 1L,
                column: "tenant_id",
                value: 1L);

            migrationBuilder.CreateIndex(
                name: "IX_tb_trams_tenant_master_tenant_code",
                schema: "trams",
                table: "tb_trams_tenant_master",
                column: "tenant_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tb_trams_role_tenant_id_role_name",
                schema: "trams",
                table: "tb_trams_role",
                columns: new[] { "tenant_id", "role_name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tb_trams_menu_master_menu_key",
                schema: "trams",
                table: "tb_trams_menu_master",
                column: "menu_key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tb_trams_driver_operator_detail_tenant_id_user_id",
                schema: "trams",
                table: "tb_trams_driver_operator_detail",
                columns: new[] { "tenant_id", "user_id" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_tb_trams_role_tb_trams_tenant_master_tenant_id",
                schema: "trams",
                table: "tb_trams_role",
                column: "tenant_id",
                principalSchema: "trams",
                principalTable: "tb_trams_tenant_master",
                principalColumn: "tenant_id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
