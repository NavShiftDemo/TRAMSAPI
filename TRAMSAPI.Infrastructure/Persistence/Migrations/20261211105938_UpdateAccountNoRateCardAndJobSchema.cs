using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TRAMSAPI.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAccountNoRateCardAndJobSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "vehicle_id",
                schema: "trams",
                table: "tb_trams_rate_card",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.Sql(
                "UPDATE trams.tb_trams_rate_card SET vehicle_id = NULL WHERE implement_asset_id IS NOT NULL;");

            migrationBuilder.AlterColumn<decimal>(
                name: "to",
                schema: "trams",
                table: "tb_trams_job",
                type: "numeric(18,2)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "from",
                schema: "trams",
                table: "tb_trams_job",
                type: "numeric(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<long>(
                name: "implement_asset_id",
                schema: "trams",
                table: "tb_trams_job",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "rate_card_id",
                schema: "trams",
                table: "tb_trams_job",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "unit_type",
                schema: "trams",
                table: "tb_trams_job",
                type: "integer",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "account_no",
                schema: "trams",
                table: "tb_trams_account_number",
                type: "character varying(256)",
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.CreateIndex(
                name: "IX_tb_trams_job_implement_asset_id",
                schema: "trams",
                table: "tb_trams_job",
                column: "implement_asset_id");

            migrationBuilder.CreateIndex(
                name: "IX_tb_trams_job_rate_card_id",
                schema: "trams",
                table: "tb_trams_job",
                column: "rate_card_id");

            migrationBuilder.AddForeignKey(
                name: "FK_tb_trams_job_tb_trams_implement_asset_implement_asset_id",
                schema: "trams",
                table: "tb_trams_job",
                column: "implement_asset_id",
                principalSchema: "trams",
                principalTable: "tb_trams_implement_asset",
                principalColumn: "implement_asset_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tb_trams_job_tb_trams_rate_card_rate_card_id",
                schema: "trams",
                table: "tb_trams_job",
                column: "rate_card_id",
                principalSchema: "trams",
                principalTable: "tb_trams_rate_card",
                principalColumn: "rate_card_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tb_trams_job_tb_trams_implement_asset_implement_asset_id",
                schema: "trams",
                table: "tb_trams_job");

            migrationBuilder.DropForeignKey(
                name: "FK_tb_trams_job_tb_trams_rate_card_rate_card_id",
                schema: "trams",
                table: "tb_trams_job");

            migrationBuilder.DropIndex(
                name: "IX_tb_trams_job_implement_asset_id",
                schema: "trams",
                table: "tb_trams_job");

            migrationBuilder.DropIndex(
                name: "IX_tb_trams_job_rate_card_id",
                schema: "trams",
                table: "tb_trams_job");

            migrationBuilder.DropColumn(
                name: "implement_asset_id",
                schema: "trams",
                table: "tb_trams_job");

            migrationBuilder.DropColumn(
                name: "rate_card_id",
                schema: "trams",
                table: "tb_trams_job");

            migrationBuilder.DropColumn(
                name: "unit_type",
                schema: "trams",
                table: "tb_trams_job");

            migrationBuilder.AlterColumn<long>(
                name: "vehicle_id",
                schema: "trams",
                table: "tb_trams_rate_card",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "to",
                schema: "trams",
                table: "tb_trams_job",
                type: "integer",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "from",
                schema: "trams",
                table: "tb_trams_job",
                type: "integer",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "account_no",
                schema: "trams",
                table: "tb_trams_account_number",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(256)",
                oldMaxLength: 256);
        }
    }
}
