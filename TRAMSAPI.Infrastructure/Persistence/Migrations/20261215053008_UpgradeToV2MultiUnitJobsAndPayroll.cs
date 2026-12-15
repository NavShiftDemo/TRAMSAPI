using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TRAMSAPI.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpgradeToV2MultiUnitJobsAndPayroll : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ── 1. Non-destructive column renames & additions ──────────────────
            migrationBuilder.RenameColumn(
                name: "salary_type",
                schema: "trams",
                table: "tb_trams_salary_config",
                newName: "salary_basis");

            migrationBuilder.RenameColumn(
                name: "waiting_time_charge",
                schema: "trams",
                table: "tb_trams_rate_card",
                newName: "waiting_charge_per_hour");

            migrationBuilder.AlterColumn<long>(
                name: "user_id",
                schema: "trams",
                table: "tb_trams_salary_config",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<int>(
                name: "crew_role_type",
                schema: "trams",
                table: "tb_trams_salary_config",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<decimal>(
                name: "default_bata",
                schema: "trams",
                table: "tb_trams_salary_config",
                type: "numeric(18,2)",
                nullable: true,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateOnly>(
                name: "effective_from",
                schema: "trams",
                table: "tb_trams_salary_config",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(2026, 1, 1));

            migrationBuilder.AddColumn<DateOnly>(
                name: "effective_to",
                schema: "trams",
                table: "tb_trams_salary_config",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "implement_asset_id",
                schema: "trams",
                table: "tb_trams_salary_config",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_active",
                schema: "trams",
                table: "tb_trams_salary_config",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_temporary_override",
                schema: "trams",
                table: "tb_trams_salary_config",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "notes",
                schema: "trams",
                table: "tb_trams_salary_config",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "vehicle_id",
                schema: "trams",
                table: "tb_trams_salary_config",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "vehicle_type_id",
                schema: "trams",
                table: "tb_trams_salary_config",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "customer_id",
                schema: "trams",
                table: "tb_trams_rate_card",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_active",
                schema: "trams",
                table: "tb_trams_rate_card",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "rate_card_name",
                schema: "trams",
                table: "tb_trams_rate_card",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "vehicle_type_id",
                schema: "trams",
                table: "tb_trams_rate_card",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "job_id",
                schema: "trams",
                table: "tb_trams_job_payment",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AlterColumn<decimal>(
                name: "total_amount",
                schema: "trams",
                table: "tb_trams_job",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "additional_amount",
                schema: "trams",
                table: "tb_trams_job",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateOnly>(
                name: "job_end_date",
                schema: "trams",
                table: "tb_trams_job",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "job_start_date",
                schema: "trams",
                table: "tb_trams_job",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(2026, 1, 1));

            migrationBuilder.AddColumn<int>(
                name: "job_status",
                schema: "trams",
                table: "tb_trams_job",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<string>(
                name: "notes",
                schema: "trams",
                table: "tb_trams_job",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "subtotal_amount",
                schema: "trams",
                table: "tb_trams_job",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "work_location",
                schema: "trams",
                table: "tb_trams_job",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "job_crew_id",
                schema: "trams",
                table: "tb_trams_amount_tally",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "job_vehicle_log_id",
                schema: "trams",
                table: "tb_trams_additional_job",
                type: "bigint",
                nullable: true);

            // ── 2. Create 4 new v2 tables BEFORE dropping v1 columns ───────────
            migrationBuilder.CreateTable(
                name: "tb_trams_job_vehicle_log",
                schema: "trams",
                columns: table => new
                {
                    job_vehicle_log_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    job_id = table.Column<long>(type: "bigint", nullable: false),
                    work_date = table.Column<DateOnly>(type: "date", nullable: false),
                    vehicle_id = table.Column<long>(type: "bigint", nullable: false),
                    implement_asset_id = table.Column<long>(type: "bigint", nullable: true),
                    rate_card_id = table.Column<long>(type: "bigint", nullable: true),
                    start_reading = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    end_reading = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    start_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    end_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    line_total_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0m),
                    remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    is_delete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_trams_job_vehicle_log", x => x.job_vehicle_log_id);
                    table.ForeignKey(
                        name: "FK_tb_trams_job_vehicle_log_tb_trams_implement_asset_implement~",
                        column: x => x.implement_asset_id,
                        principalSchema: "trams",
                        principalTable: "tb_trams_implement_asset",
                        principalColumn: "implement_asset_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tb_trams_job_vehicle_log_tb_trams_job_job_id",
                        column: x => x.job_id,
                        principalSchema: "trams",
                        principalTable: "tb_trams_job",
                        principalColumn: "job_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tb_trams_job_vehicle_log_tb_trams_rate_card_rate_card_id",
                        column: x => x.rate_card_id,
                        principalSchema: "trams",
                        principalTable: "tb_trams_rate_card",
                        principalColumn: "rate_card_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tb_trams_job_vehicle_log_tb_trams_vehicle_vehicle_id",
                        column: x => x.vehicle_id,
                        principalSchema: "trams",
                        principalTable: "tb_trams_vehicle",
                        principalColumn: "vehicle_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tb_trams_rate_card_item",
                schema: "trams",
                columns: table => new
                {
                    rate_card_item_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    rate_card_id = table.Column<long>(type: "bigint", nullable: false),
                    charge_type = table.Column<int>(type: "integer", nullable: false),
                    unit_type = table.Column<int>(type: "integer", nullable: false),
                    unit_rate = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    min_units = table.Column<decimal>(type: "numeric(18,2)", nullable: true, defaultValue: 0m),
                    is_mandatory = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_delete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_trams_rate_card_item", x => x.rate_card_item_id);
                    table.ForeignKey(
                        name: "FK_tb_trams_rate_card_item_tb_trams_rate_card_rate_card_id",
                        column: x => x.rate_card_id,
                        principalSchema: "trams",
                        principalTable: "tb_trams_rate_card",
                        principalColumn: "rate_card_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tb_trams_job_billing_item",
                schema: "trams",
                columns: table => new
                {
                    job_billing_item_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    job_vehicle_log_id = table.Column<long>(type: "bigint", nullable: false),
                    charge_type = table.Column<int>(type: "integer", nullable: false),
                    unit_type = table.Column<int>(type: "integer", nullable: false),
                    quantity = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    rate_per_unit = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    description = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    is_delete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_trams_job_billing_item", x => x.job_billing_item_id);
                    table.ForeignKey(
                        name: "FK_tb_trams_job_billing_item_tb_trams_job_vehicle_log_job_vehi~",
                        column: x => x.job_vehicle_log_id,
                        principalSchema: "trams",
                        principalTable: "tb_trams_job_vehicle_log",
                        principalColumn: "job_vehicle_log_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tb_trams_job_crew_assignment",
                schema: "trams",
                columns: table => new
                {
                    job_crew_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenant_id = table.Column<long>(type: "bigint", nullable: false),
                    job_vehicle_log_id = table.Column<long>(type: "bigint", nullable: false),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    crew_role_type = table.Column<int>(type: "integer", nullable: false),
                    salary_config_id = table.Column<long>(type: "bigint", nullable: true),
                    salary_basis = table.Column<int>(type: "integer", nullable: false),
                    worked_units = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 1m),
                    rate_applied = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0m),
                    earned_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false, defaultValue: 0m),
                    bata_allowance = table.Column<decimal>(type: "numeric(18,2)", nullable: true, defaultValue: 0m),
                    is_rate_overridden = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    override_reason = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    is_settled = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<long>(type: "bigint", nullable: true),
                    is_delete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_trams_job_crew_assignment", x => x.job_crew_id);
                    table.ForeignKey(
                        name: "FK_tb_trams_job_crew_assignment_tb_trams_job_vehicle_log_job_v~",
                        column: x => x.job_vehicle_log_id,
                        principalSchema: "trams",
                        principalTable: "tb_trams_job_vehicle_log",
                        principalColumn: "job_vehicle_log_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tb_trams_job_crew_assignment_tb_trams_salary_config_salary_~",
                        column: x => x.salary_config_id,
                        principalSchema: "trams",
                        principalTable: "tb_trams_salary_config",
                        principalColumn: "salary_config_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tb_trams_job_crew_assignment_tb_trams_user_user_id",
                        column: x => x.user_id,
                        principalSchema: "trams",
                        principalTable: "tb_trams_user",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                schema: "trams",
                table: "tb_trams_table_list",
                columns: new[] { "table_list_id", "created_at", "table_name" },
                values: new object[,]
                {
                    { 33L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "tb_trams_rate_card_item" },
                    { 34L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "tb_trams_job_vehicle_log" },
                    { 35L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "tb_trams_job_billing_item" },
                    { 36L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "tb_trams_job_crew_assignment" }
                });

            // ── 3. Backfill v1 data into v2 structure BEFORE dropping columns ─
            migrationBuilder.Sql(@"
-- Backfill RateCard header fields and child RateCardItems
UPDATE trams.tb_trams_rate_card rc
SET rate_card_name = COALESCE(NULLIF(TRIM(rc.description), ''), 'Rate Card #' || rc.rate_card_id::text),
    vehicle_type_id = COALESCE(
        rc.vehicle_type_id,
        (SELECT v.vehicle_type_id FROM trams.tb_trams_vehicle v WHERE v.vehicle_id = rc.vehicle_id LIMIT 1)
    );

INSERT INTO trams.tb_trams_rate_card_item (
    tenant_id, rate_card_id, charge_type, unit_type, unit_rate, min_units, is_mandatory, is_delete
)
SELECT
    rc.tenant_id,
    rc.rate_card_id,
    CASE WHEN rc.implement_asset_id IS NOT NULL THEN 3 ELSE 1 END,
    rc.calculation_type_1,
    rc.amount,
    0,
    true,
    rc.is_delete
FROM trams.tb_trams_rate_card rc;

INSERT INTO trams.tb_trams_rate_card_item (
    tenant_id, rate_card_id, charge_type, unit_type, unit_rate, min_units, is_mandatory, is_delete
)
SELECT
    rc.tenant_id,
    rc.rate_card_id,
    2,
    rc.calculation_type_2,
    0,
    0,
    false,
    rc.is_delete
FROM trams.tb_trams_rate_card rc
WHERE rc.calculation_type_2 IS NOT NULL;

-- Backfill Job headers and roll-up totals
UPDATE trams.tb_trams_job j
SET job_start_date = (j.created_at AT TIME ZONE 'UTC')::date,
    job_end_date   = (j.created_at AT TIME ZONE 'UTC')::date,
    subtotal_amount = j.total_amount,
    additional_amount = COALESCE((
        SELECT SUM(a.amount) FROM trams.tb_trams_additional_job a
        WHERE a.job_id = j.job_id AND a.is_delete = false
    ), 0),
    total_amount   = j.total_amount + COALESCE((
        SELECT SUM(a.amount) FROM trams.tb_trams_additional_job a
        WHERE a.job_id = j.job_id AND a.is_delete = false
    ), 0),
    job_status     = 3;

-- Backfill JobVehicleLogs from existing jobs
INSERT INTO trams.tb_trams_job_vehicle_log (
    tenant_id, job_id, work_date, vehicle_id, implement_asset_id, rate_card_id,
    start_reading, end_reading, line_total_amount, created_at, created_by, is_delete
)
SELECT
    j.tenant_id, j.job_id, (j.created_at AT TIME ZONE 'UTC')::date, j.vehicle_id,
    j.implement_asset_id,
    CASE WHEN EXISTS (SELECT 1 FROM trams.tb_trams_rate_card r WHERE r.rate_card_id = j.rate_card_id) THEN j.rate_card_id ELSE NULL END,
    j.""from"", j.""to"", j.subtotal_amount,
    j.created_at, j.created_by, j.is_delete
FROM trams.tb_trams_job j
WHERE EXISTS (SELECT 1 FROM trams.tb_trams_vehicle v WHERE v.vehicle_id = j.vehicle_id);

-- Backfill JobBillingItems from those JobVehicleLogs
INSERT INTO trams.tb_trams_job_billing_item (
    tenant_id, job_vehicle_log_id, charge_type, unit_type, quantity, rate_per_unit, amount, is_delete
)
SELECT
    l.tenant_id,
    l.job_vehicle_log_id,
    CASE WHEN l.implement_asset_id IS NOT NULL THEN 3 ELSE 1 END,
    COALESCE(j.unit_type, 10),
    CASE WHEN j.""to"" IS NOT NULL AND j.""to"" > j.""from"" THEN (j.""to"" - j.""from"") ELSE 1 END,
    ROUND(l.line_total_amount / CASE WHEN j.""to"" IS NOT NULL AND j.""to"" > j.""from"" THEN (j.""to"" - j.""from"") ELSE 1 END, 2),
    l.line_total_amount,
    l.is_delete
FROM trams.tb_trams_job_vehicle_log l
INNER JOIN trams.tb_trams_job j ON j.job_id = l.job_id;

-- Conditionally backfill JobCrewAssignments if driver_id still exists on tb_trams_job
DO $$
BEGIN
    IF EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = 'trams' AND table_name = 'tb_trams_job' AND column_name = 'driver_id'
    ) THEN
        EXECUTE '
            INSERT INTO trams.tb_trams_job_crew_assignment (
                tenant_id, job_vehicle_log_id, user_id, crew_role_type, salary_config_id,
                salary_basis, worked_units, rate_applied, earned_amount, bata_allowance,
                is_rate_overridden, is_settled, created_at, created_by, is_delete
            )
            SELECT
                l.tenant_id, l.job_vehicle_log_id, j.driver_id, 1, NULL,
                2, 1, 0, 0, 0,
                false, false, l.created_at, l.created_by, l.is_delete
            FROM trams.tb_trams_job_vehicle_log l
            INNER JOIN trams.tb_trams_job j ON j.job_id = l.job_id
            WHERE j.driver_id IS NOT NULL
              AND EXISTS (SELECT 1 FROM trams.tb_trams_user u WHERE u.user_id = j.driver_id);
        ';
    END IF;
END $$;

-- Link existing AdditionalJob rows to the created JobVehicleLog
UPDATE trams.tb_trams_additional_job a
SET job_vehicle_log_id = (
    SELECT l.job_vehicle_log_id FROM trams.tb_trams_job_vehicle_log l
    WHERE l.job_id = a.job_id
    ORDER BY l.job_vehicle_log_id
    LIMIT 1
)
WHERE a.job_vehicle_log_id IS NULL;

-- Backfill JobPayment.job_id by matching (tenant_id, job_key)
UPDATE trams.tb_trams_job_payment p
SET job_id = j.job_id
FROM trams.tb_trams_job j
WHERE j.tenant_id = p.tenant_id
  AND UPPER(j.job_key) = UPPER(p.job_key);

-- Backfill SalaryConfig v2 fields and convert old UnitsType values into SalaryBasisType
UPDATE trams.tb_trams_salary_config
SET crew_role_type = 1,
    salary_basis = CASE salary_basis
        WHEN 1 THEN 3
        WHEN 2 THEN 4
        WHEN 3 THEN 2
        ELSE 2
    END,
    effective_from = (created_at AT TIME ZONE 'UTC')::date,
    default_bata = 0,
    is_temporary_override = false,
    is_active = true;
");

            // ── 4. Safely drop v1 constraints, indexes & deprecated columns ────
            migrationBuilder.Sql(@"
ALTER TABLE trams.tb_trams_job DROP CONSTRAINT IF EXISTS ""FK_tb_trams_job_tb_trams_implement_asset_implement_asset_id"";
ALTER TABLE trams.tb_trams_job DROP CONSTRAINT IF EXISTS ""FK_tb_trams_job_tb_trams_rate_card_rate_card_id"";
ALTER TABLE trams.tb_trams_job DROP CONSTRAINT IF EXISTS ""FK_tb_trams_job_tb_trams_user_driver_id"";
ALTER TABLE trams.tb_trams_job DROP CONSTRAINT IF EXISTS ""FK_tb_trams_job_tb_trams_vehicle_vehicle_id"";

DROP INDEX IF EXISTS trams.""IX_tb_trams_job_driver_id"";
DROP INDEX IF EXISTS trams.""IX_tb_trams_job_implement_asset_id"";
DROP INDEX IF EXISTS trams.""IX_tb_trams_job_rate_card_id"";
DROP INDEX IF EXISTS trams.""IX_tb_trams_job_vehicle_id"";
DROP INDEX IF EXISTS trams.ix_tb_trams_job_tenant_driver;
DROP INDEX IF EXISTS trams.ix_tb_trams_job_tenant_vehicle;
DROP INDEX IF EXISTS trams.ix_tb_trams_job_tenant_job_key;
DROP INDEX IF EXISTS trams.ix_tb_trams_rate_card_tenant_vehicle_impl;
DROP INDEX IF EXISTS trams.ix_tb_trams_salary_config_tenant_user;

ALTER TABLE trams.tb_trams_job DROP COLUMN IF EXISTS driver_id;
");

            migrationBuilder.DropColumn(
                name: "amount",
                schema: "trams",
                table: "tb_trams_rate_card");

            migrationBuilder.DropColumn(
                name: "calculation_type_1",
                schema: "trams",
                table: "tb_trams_rate_card");

            migrationBuilder.DropColumn(
                name: "calculation_type_2",
                schema: "trams",
                table: "tb_trams_rate_card");

            migrationBuilder.DropColumn(
                name: "additional_details",
                schema: "trams",
                table: "tb_trams_job");

            migrationBuilder.DropColumn(
                name: "from",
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
                name: "to",
                schema: "trams",
                table: "tb_trams_job");

            migrationBuilder.DropColumn(
                name: "unit_type",
                schema: "trams",
                table: "tb_trams_job");

            migrationBuilder.DropColumn(
                name: "vehicle_id",
                schema: "trams",
                table: "tb_trams_job");

            // ── 5. Create v2 indexes (idempotent for pre-existing perf indexes)
            migrationBuilder.Sql(@"
CREATE INDEX IF NOT EXISTS ""IX_tb_trams_salary_config_implement_asset_id"" ON trams.tb_trams_salary_config (implement_asset_id);
CREATE INDEX IF NOT EXISTS ""IX_tb_trams_salary_config_vehicle_id"" ON trams.tb_trams_salary_config (vehicle_id);
CREATE INDEX IF NOT EXISTS ""IX_tb_trams_salary_config_vehicle_type_id"" ON trams.tb_trams_salary_config (vehicle_type_id);
CREATE INDEX IF NOT EXISTS ix_tb_trams_salary_config_lookup ON trams.tb_trams_salary_config (tenant_id, user_id, crew_role_type, is_active) WHERE is_delete = false;

CREATE INDEX IF NOT EXISTS ""IX_tb_trams_rate_card_vehicle_type_id"" ON trams.tb_trams_rate_card (vehicle_type_id);
CREATE INDEX IF NOT EXISTS ix_tb_trams_rate_card_tenant_vtype_veh ON trams.tb_trams_rate_card (tenant_id, vehicle_type_id, vehicle_id) WHERE is_delete = false;

CREATE INDEX IF NOT EXISTS ""IX_tb_trams_job_payment_job_id"" ON trams.tb_trams_job_payment (job_id);
CREATE INDEX IF NOT EXISTS ix_tb_trams_job_payment_tenant_job ON trams.tb_trams_job_payment (tenant_id, job_id) WHERE is_delete = false;
CREATE INDEX IF NOT EXISTS ix_tb_trams_job_payment_tenant_job_key ON trams.tb_trams_job_payment (tenant_id, job_key) WHERE is_delete = false;
CREATE INDEX IF NOT EXISTS ix_tb_trams_job_payment_tenant_status ON trams.tb_trams_job_payment (tenant_id, settlement_status) WHERE is_delete = false;

CREATE UNIQUE INDEX IF NOT EXISTS ""UX_tb_trams_job_tenant_job_key"" ON trams.tb_trams_job (tenant_id, job_key) WHERE is_delete = false;
CREATE INDEX IF NOT EXISTS ix_tb_trams_job_tenant_created ON trams.tb_trams_job (tenant_id, created_at DESC) WHERE is_delete = false;

CREATE INDEX IF NOT EXISTS ""IX_tb_trams_amount_tally_job_crew_id"" ON trams.tb_trams_amount_tally (job_crew_id);
CREATE INDEX IF NOT EXISTS ix_tb_trams_amount_tally_tenant_created ON trams.tb_trams_amount_tally (tenant_id, created_at DESC) WHERE is_delete = false;

CREATE INDEX IF NOT EXISTS ""IX_tb_trams_additional_job_job_vehicle_log_id"" ON trams.tb_trams_additional_job (job_vehicle_log_id);
CREATE INDEX IF NOT EXISTS ix_tb_trams_additional_job_tenant_job ON trams.tb_trams_additional_job (tenant_id, job_id) WHERE is_delete = false;

CREATE INDEX IF NOT EXISTS ""IX_tb_trams_job_billing_item_job_vehicle_log_id"" ON trams.tb_trams_job_billing_item (job_vehicle_log_id);
CREATE INDEX IF NOT EXISTS ix_tb_trams_jbi_tenant_log ON trams.tb_trams_job_billing_item (tenant_id, job_vehicle_log_id) WHERE is_delete = false;

CREATE INDEX IF NOT EXISTS ""IX_tb_trams_job_crew_assignment_job_vehicle_log_id"" ON trams.tb_trams_job_crew_assignment (job_vehicle_log_id);
CREATE INDEX IF NOT EXISTS ""IX_tb_trams_job_crew_assignment_salary_config_id"" ON trams.tb_trams_job_crew_assignment (salary_config_id);
CREATE INDEX IF NOT EXISTS ""IX_tb_trams_job_crew_assignment_user_id"" ON trams.tb_trams_job_crew_assignment (user_id);
CREATE INDEX IF NOT EXISTS ix_tb_trams_job_crew_log ON trams.tb_trams_job_crew_assignment (tenant_id, job_vehicle_log_id) WHERE is_delete = false;
CREATE INDEX IF NOT EXISTS ix_tb_trams_job_crew_user_settled ON trams.tb_trams_job_crew_assignment (tenant_id, user_id, is_settled) WHERE is_delete = false;

CREATE INDEX IF NOT EXISTS ""IX_tb_trams_job_vehicle_log_implement_asset_id"" ON trams.tb_trams_job_vehicle_log (implement_asset_id);
CREATE INDEX IF NOT EXISTS ""IX_tb_trams_job_vehicle_log_job_id"" ON trams.tb_trams_job_vehicle_log (job_id);
CREATE INDEX IF NOT EXISTS ""IX_tb_trams_job_vehicle_log_rate_card_id"" ON trams.tb_trams_job_vehicle_log (rate_card_id);
CREATE INDEX IF NOT EXISTS ""IX_tb_trams_job_vehicle_log_vehicle_id"" ON trams.tb_trams_job_vehicle_log (vehicle_id);
CREATE INDEX IF NOT EXISTS ix_tb_trams_jvl_tenant_job ON trams.tb_trams_job_vehicle_log (tenant_id, job_id) WHERE is_delete = false;
CREATE INDEX IF NOT EXISTS ix_tb_trams_jvl_tenant_vehicle_date ON trams.tb_trams_job_vehicle_log (tenant_id, vehicle_id, work_date DESC) WHERE is_delete = false;

CREATE INDEX IF NOT EXISTS ""IX_tb_trams_rate_card_item_rate_card_id"" ON trams.tb_trams_rate_card_item (rate_card_id);
CREATE INDEX IF NOT EXISTS ix_tb_trams_rate_card_item_card ON trams.tb_trams_rate_card_item (tenant_id, rate_card_id) WHERE is_delete = false;
");

            // ── 6. Add v2 Foreign Keys after data backfill ───────────────────
            migrationBuilder.AddForeignKey(
                name: "FK_tb_trams_additional_job_tb_trams_job_vehicle_log_job_vehicl~",
                schema: "trams",
                table: "tb_trams_additional_job",
                column: "job_vehicle_log_id",
                principalSchema: "trams",
                principalTable: "tb_trams_job_vehicle_log",
                principalColumn: "job_vehicle_log_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tb_trams_amount_tally_tb_trams_job_crew_assignment_job_crew~",
                schema: "trams",
                table: "tb_trams_amount_tally",
                column: "job_crew_id",
                principalSchema: "trams",
                principalTable: "tb_trams_job_crew_assignment",
                principalColumn: "job_crew_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tb_trams_job_payment_tb_trams_job_job_id",
                schema: "trams",
                table: "tb_trams_job_payment",
                column: "job_id",
                principalSchema: "trams",
                principalTable: "tb_trams_job",
                principalColumn: "job_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tb_trams_rate_card_tb_trams_vehicle_type_vehicle_type_id",
                schema: "trams",
                table: "tb_trams_rate_card",
                column: "vehicle_type_id",
                principalSchema: "trams",
                principalTable: "tb_trams_vehicle_type",
                principalColumn: "vehicle_type_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tb_trams_salary_config_tb_trams_implement_asset_implement_a~",
                schema: "trams",
                table: "tb_trams_salary_config",
                column: "implement_asset_id",
                principalSchema: "trams",
                principalTable: "tb_trams_implement_asset",
                principalColumn: "implement_asset_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tb_trams_salary_config_tb_trams_vehicle_type_vehicle_type_id",
                schema: "trams",
                table: "tb_trams_salary_config",
                column: "vehicle_type_id",
                principalSchema: "trams",
                principalTable: "tb_trams_vehicle_type",
                principalColumn: "vehicle_type_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tb_trams_salary_config_tb_trams_vehicle_vehicle_id",
                schema: "trams",
                table: "tb_trams_salary_config",
                column: "vehicle_id",
                principalSchema: "trams",
                principalTable: "tb_trams_vehicle",
                principalColumn: "vehicle_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tb_trams_additional_job_tb_trams_job_vehicle_log_job_vehicl~",
                schema: "trams",
                table: "tb_trams_additional_job");

            migrationBuilder.DropForeignKey(
                name: "FK_tb_trams_amount_tally_tb_trams_job_crew_assignment_job_crew~",
                schema: "trams",
                table: "tb_trams_amount_tally");

            migrationBuilder.DropForeignKey(
                name: "FK_tb_trams_job_payment_tb_trams_job_job_id",
                schema: "trams",
                table: "tb_trams_job_payment");

            migrationBuilder.DropForeignKey(
                name: "FK_tb_trams_rate_card_tb_trams_vehicle_type_vehicle_type_id",
                schema: "trams",
                table: "tb_trams_rate_card");

            migrationBuilder.DropForeignKey(
                name: "FK_tb_trams_salary_config_tb_trams_implement_asset_implement_a~",
                schema: "trams",
                table: "tb_trams_salary_config");

            migrationBuilder.DropForeignKey(
                name: "FK_tb_trams_salary_config_tb_trams_vehicle_type_vehicle_type_id",
                schema: "trams",
                table: "tb_trams_salary_config");

            migrationBuilder.DropForeignKey(
                name: "FK_tb_trams_salary_config_tb_trams_vehicle_vehicle_id",
                schema: "trams",
                table: "tb_trams_salary_config");

            migrationBuilder.DropTable(
                name: "tb_trams_job_billing_item",
                schema: "trams");

            migrationBuilder.DropTable(
                name: "tb_trams_job_crew_assignment",
                schema: "trams");

            migrationBuilder.DropTable(
                name: "tb_trams_rate_card_item",
                schema: "trams");

            migrationBuilder.DropTable(
                name: "tb_trams_job_vehicle_log",
                schema: "trams");

            migrationBuilder.DropIndex(
                name: "IX_tb_trams_salary_config_implement_asset_id",
                schema: "trams",
                table: "tb_trams_salary_config");

            migrationBuilder.DropIndex(
                name: "IX_tb_trams_salary_config_vehicle_id",
                schema: "trams",
                table: "tb_trams_salary_config");

            migrationBuilder.DropIndex(
                name: "IX_tb_trams_salary_config_vehicle_type_id",
                schema: "trams",
                table: "tb_trams_salary_config");

            migrationBuilder.DropIndex(
                name: "ix_tb_trams_salary_config_lookup",
                schema: "trams",
                table: "tb_trams_salary_config");

            migrationBuilder.DropIndex(
                name: "IX_tb_trams_rate_card_vehicle_type_id",
                schema: "trams",
                table: "tb_trams_rate_card");

            migrationBuilder.DropIndex(
                name: "ix_tb_trams_rate_card_tenant_vtype_veh",
                schema: "trams",
                table: "tb_trams_rate_card");

            migrationBuilder.DropIndex(
                name: "IX_tb_trams_job_payment_job_id",
                schema: "trams",
                table: "tb_trams_job_payment");

            migrationBuilder.DropIndex(
                name: "ix_tb_trams_job_payment_tenant_job",
                schema: "trams",
                table: "tb_trams_job_payment");

            migrationBuilder.DropIndex(
                name: "ix_tb_trams_job_payment_tenant_job_key",
                schema: "trams",
                table: "tb_trams_job_payment");

            migrationBuilder.DropIndex(
                name: "ix_tb_trams_job_payment_tenant_status",
                schema: "trams",
                table: "tb_trams_job_payment");

            migrationBuilder.DropIndex(
                name: "UX_tb_trams_job_tenant_job_key",
                schema: "trams",
                table: "tb_trams_job");

            migrationBuilder.DropIndex(
                name: "ix_tb_trams_job_tenant_created",
                schema: "trams",
                table: "tb_trams_job");

            migrationBuilder.DropIndex(
                name: "IX_tb_trams_amount_tally_job_crew_id",
                schema: "trams",
                table: "tb_trams_amount_tally");

            migrationBuilder.DropIndex(
                name: "ix_tb_trams_amount_tally_tenant_created",
                schema: "trams",
                table: "tb_trams_amount_tally");

            migrationBuilder.DropIndex(
                name: "IX_tb_trams_additional_job_job_vehicle_log_id",
                schema: "trams",
                table: "tb_trams_additional_job");

            migrationBuilder.DropIndex(
                name: "ix_tb_trams_additional_job_tenant_job",
                schema: "trams",
                table: "tb_trams_additional_job");

            migrationBuilder.DeleteData(
                schema: "trams",
                table: "tb_trams_table_list",
                keyColumn: "table_list_id",
                keyValue: 33L);

            migrationBuilder.DeleteData(
                schema: "trams",
                table: "tb_trams_table_list",
                keyColumn: "table_list_id",
                keyValue: 34L);

            migrationBuilder.DeleteData(
                schema: "trams",
                table: "tb_trams_table_list",
                keyColumn: "table_list_id",
                keyValue: 35L);

            migrationBuilder.DeleteData(
                schema: "trams",
                table: "tb_trams_table_list",
                keyColumn: "table_list_id",
                keyValue: 36L);

            migrationBuilder.DropColumn(
                name: "crew_role_type",
                schema: "trams",
                table: "tb_trams_salary_config");

            migrationBuilder.DropColumn(
                name: "default_bata",
                schema: "trams",
                table: "tb_trams_salary_config");

            migrationBuilder.DropColumn(
                name: "effective_from",
                schema: "trams",
                table: "tb_trams_salary_config");

            migrationBuilder.DropColumn(
                name: "effective_to",
                schema: "trams",
                table: "tb_trams_salary_config");

            migrationBuilder.DropColumn(
                name: "implement_asset_id",
                schema: "trams",
                table: "tb_trams_salary_config");

            migrationBuilder.DropColumn(
                name: "is_active",
                schema: "trams",
                table: "tb_trams_salary_config");

            migrationBuilder.DropColumn(
                name: "is_temporary_override",
                schema: "trams",
                table: "tb_trams_salary_config");

            migrationBuilder.DropColumn(
                name: "notes",
                schema: "trams",
                table: "tb_trams_salary_config");

            migrationBuilder.DropColumn(
                name: "vehicle_id",
                schema: "trams",
                table: "tb_trams_salary_config");

            migrationBuilder.DropColumn(
                name: "vehicle_type_id",
                schema: "trams",
                table: "tb_trams_salary_config");

            migrationBuilder.DropColumn(
                name: "customer_id",
                schema: "trams",
                table: "tb_trams_rate_card");

            migrationBuilder.DropColumn(
                name: "is_active",
                schema: "trams",
                table: "tb_trams_rate_card");

            migrationBuilder.DropColumn(
                name: "rate_card_name",
                schema: "trams",
                table: "tb_trams_rate_card");

            migrationBuilder.DropColumn(
                name: "vehicle_type_id",
                schema: "trams",
                table: "tb_trams_rate_card");

            migrationBuilder.DropColumn(
                name: "job_id",
                schema: "trams",
                table: "tb_trams_job_payment");

            migrationBuilder.DropColumn(
                name: "additional_amount",
                schema: "trams",
                table: "tb_trams_job");

            migrationBuilder.DropColumn(
                name: "job_end_date",
                schema: "trams",
                table: "tb_trams_job");

            migrationBuilder.DropColumn(
                name: "job_start_date",
                schema: "trams",
                table: "tb_trams_job");

            migrationBuilder.DropColumn(
                name: "job_status",
                schema: "trams",
                table: "tb_trams_job");

            migrationBuilder.DropColumn(
                name: "notes",
                schema: "trams",
                table: "tb_trams_job");

            migrationBuilder.DropColumn(
                name: "subtotal_amount",
                schema: "trams",
                table: "tb_trams_job");

            migrationBuilder.DropColumn(
                name: "work_location",
                schema: "trams",
                table: "tb_trams_job");

            migrationBuilder.DropColumn(
                name: "job_crew_id",
                schema: "trams",
                table: "tb_trams_amount_tally");

            migrationBuilder.DropColumn(
                name: "job_vehicle_log_id",
                schema: "trams",
                table: "tb_trams_additional_job");

            migrationBuilder.RenameColumn(
                name: "salary_basis",
                schema: "trams",
                table: "tb_trams_salary_config",
                newName: "salary_type");

            migrationBuilder.RenameColumn(
                name: "waiting_charge_per_hour",
                schema: "trams",
                table: "tb_trams_rate_card",
                newName: "waiting_time_charge");

            migrationBuilder.AlterColumn<long>(
                name: "user_id",
                schema: "trams",
                table: "tb_trams_salary_config",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "amount",
                schema: "trams",
                table: "tb_trams_rate_card",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "calculation_type_1",
                schema: "trams",
                table: "tb_trams_rate_card",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "calculation_type_2",
                schema: "trams",
                table: "tb_trams_rate_card",
                type: "integer",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "total_amount",
                schema: "trams",
                table: "tb_trams_job",
                type: "numeric(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldDefaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "additional_details",
                schema: "trams",
                table: "tb_trams_job",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "driver_id",
                schema: "trams",
                table: "tb_trams_job",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<decimal>(
                name: "from",
                schema: "trams",
                table: "tb_trams_job",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);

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

            migrationBuilder.AddColumn<decimal>(
                name: "to",
                schema: "trams",
                table: "tb_trams_job",
                type: "numeric(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "unit_type",
                schema: "trams",
                table: "tb_trams_job",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "vehicle_id",
                schema: "trams",
                table: "tb_trams_job",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_tb_trams_job_driver_id",
                schema: "trams",
                table: "tb_trams_job",
                column: "driver_id");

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

            migrationBuilder.CreateIndex(
                name: "IX_tb_trams_job_vehicle_id",
                schema: "trams",
                table: "tb_trams_job",
                column: "vehicle_id");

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

            migrationBuilder.AddForeignKey(
                name: "FK_tb_trams_job_tb_trams_user_driver_id",
                schema: "trams",
                table: "tb_trams_job",
                column: "driver_id",
                principalSchema: "trams",
                principalTable: "tb_trams_user",
                principalColumn: "user_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tb_trams_job_tb_trams_vehicle_vehicle_id",
                schema: "trams",
                table: "tb_trams_job",
                column: "vehicle_id",
                principalSchema: "trams",
                principalTable: "tb_trams_vehicle",
                principalColumn: "vehicle_id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
