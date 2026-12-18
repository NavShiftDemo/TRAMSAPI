using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TRAMSAPI.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPerformanceIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE INDEX IF NOT EXISTS ix_tb_trams_user_lower_email_active
    ON trams.tb_trams_user (LOWER(email)) WHERE is_delete = false;
CREATE INDEX IF NOT EXISTS ix_tb_trams_user_tenant_created
    ON trams.tb_trams_user (tenant_id, created_at DESC) WHERE is_delete = false;

CREATE INDEX IF NOT EXISTS ix_tb_trams_role_tenant_sys_active
    ON trams.tb_trams_role (tenant_id, is_system_role, is_active) WHERE is_delete = false;
CREATE INDEX IF NOT EXISTS ix_tb_trams_user_role_mapping_tenant_user_active
    ON trams.tb_trams_user_role_mapping (tenant_id, user_id, is_active) WHERE is_delete = false;
CREATE INDEX IF NOT EXISTS ix_tb_trams_access_perm_tenant_role_active
    ON trams.tb_trams_access_permission_mapping (tenant_id, role_id, is_active) WHERE is_delete = false;
CREATE INDEX IF NOT EXISTS ix_tb_trams_access_perm_tenant_user_active
    ON trams.tb_trams_access_permission_mapping (tenant_id, user_id, is_active) WHERE is_delete = false;

CREATE INDEX IF NOT EXISTS ix_tb_trams_data_audit_tenant_timestamp
    ON trams.tb_trams_data_audit (tenant_id, timestamp DESC);
CREATE INDEX IF NOT EXISTS ix_tb_trams_error_log_created_at
    ON trams.tb_trams_error_log (created_at DESC);
CREATE INDEX IF NOT EXISTS ix_tb_trams_error_log_tenant_created_at
    ON trams.tb_trams_error_log (tenant_id, created_at DESC);
CREATE INDEX IF NOT EXISTS ix_tb_trams_user_login_history_tenant_event
    ON trams.tb_trams_user_login_history (tenant_id, event_time DESC);

CREATE INDEX IF NOT EXISTS ix_tb_trams_job_tenant_created
    ON trams.tb_trams_job (tenant_id, created_at DESC) WHERE is_delete = false;
CREATE INDEX IF NOT EXISTS ix_tb_trams_job_tenant_vehicle
    ON trams.tb_trams_job (tenant_id, vehicle_id) WHERE is_delete = false;
DO $$
BEGIN
    IF EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = 'trams' AND table_name = 'tb_trams_job' AND column_name = 'driver_id'
    ) THEN
        CREATE INDEX IF NOT EXISTS ix_tb_trams_job_tenant_driver
            ON trams.tb_trams_job (tenant_id, driver_id) WHERE is_delete = false;
    END IF;
END $$;
CREATE INDEX IF NOT EXISTS ix_tb_trams_job_tenant_job_key
    ON trams.tb_trams_job (tenant_id, job_key) WHERE is_delete = false;

CREATE INDEX IF NOT EXISTS ix_tb_trams_job_payment_tenant_job_key
    ON trams.tb_trams_job_payment (tenant_id, job_key) WHERE is_delete = false;
CREATE INDEX IF NOT EXISTS ix_tb_trams_job_payment_tenant_status
    ON trams.tb_trams_job_payment (tenant_id, settlement_status) WHERE is_delete = false;
CREATE INDEX IF NOT EXISTS ix_tb_trams_additional_job_tenant_job
    ON trams.tb_trams_additional_job (tenant_id, job_id) WHERE is_delete = false;

CREATE INDEX IF NOT EXISTS ix_tb_trams_expense_tenant_date
    ON trams.tb_trams_expense (tenant_id, expense_date DESC) WHERE is_delete = false;
CREATE INDEX IF NOT EXISTS ix_tb_trams_expense_tenant_vehicle
    ON trams.tb_trams_expense (tenant_id, vehicle_id) WHERE is_delete = false;

CREATE INDEX IF NOT EXISTS ix_tb_trams_vehicle_tenant_created
    ON trams.tb_trams_vehicle (tenant_id, created_at DESC) WHERE is_delete = false;
CREATE INDEX IF NOT EXISTS ix_tb_trams_vehicle_tenant_status
    ON trams.tb_trams_vehicle (tenant_id, vehicle_status) WHERE is_delete = false;
CREATE INDEX IF NOT EXISTS ix_tb_trams_vehicle_tenant_number
    ON trams.tb_trams_vehicle (tenant_id, vehicle_number) WHERE is_delete = false;

CREATE INDEX IF NOT EXISTS ix_tb_trams_implement_asset_tenant_created
    ON trams.tb_trams_implement_asset (tenant_id, created_at DESC) WHERE is_delete = false;
CREATE INDEX IF NOT EXISTS ix_tb_trams_rate_card_tenant_vehicle_impl
    ON trams.tb_trams_rate_card (tenant_id, vehicle_id, implement_asset_id) WHERE is_delete = false;

CREATE INDEX IF NOT EXISTS ix_tb_trams_account_number_tenant_user
    ON trams.tb_trams_account_number (tenant_id, user_id) WHERE is_delete = false;
CREATE INDEX IF NOT EXISTS ix_tb_trams_amount_tally_tenant_created
    ON trams.tb_trams_amount_tally (tenant_id, created_at DESC) WHERE is_delete = false;
CREATE INDEX IF NOT EXISTS ix_tb_trams_salary_config_tenant_user
    ON trams.tb_trams_salary_config (tenant_id, user_id) WHERE is_delete = false;
CREATE INDEX IF NOT EXISTS ix_tb_trams_maint_rec_tenant_service_date
    ON trams.tb_trams_vehicle_maintenance_record (tenant_id, service_date DESC) WHERE is_delete = false;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DROP INDEX IF EXISTS trams.ix_tb_trams_user_lower_email_active;
DROP INDEX IF EXISTS trams.ix_tb_trams_user_tenant_created;
DROP INDEX IF EXISTS trams.ix_tb_trams_role_tenant_sys_active;
DROP INDEX IF EXISTS trams.ix_tb_trams_user_role_mapping_tenant_user_active;
DROP INDEX IF EXISTS trams.ix_tb_trams_access_perm_tenant_role_active;
DROP INDEX IF EXISTS trams.ix_tb_trams_access_perm_tenant_user_active;
DROP INDEX IF EXISTS trams.ix_tb_trams_data_audit_tenant_timestamp;
DROP INDEX IF EXISTS trams.ix_tb_trams_error_log_created_at;
DROP INDEX IF EXISTS trams.ix_tb_trams_error_log_tenant_created_at;
DROP INDEX IF EXISTS trams.ix_tb_trams_user_login_history_tenant_event;
DROP INDEX IF EXISTS trams.ix_tb_trams_job_tenant_created;
DROP INDEX IF EXISTS trams.ix_tb_trams_job_tenant_vehicle;
DROP INDEX IF EXISTS trams.ix_tb_trams_job_tenant_driver;
DROP INDEX IF EXISTS trams.ix_tb_trams_job_tenant_job_key;
DROP INDEX IF EXISTS trams.ix_tb_trams_job_payment_tenant_job_key;
DROP INDEX IF EXISTS trams.ix_tb_trams_job_payment_tenant_status;
DROP INDEX IF EXISTS trams.ix_tb_trams_additional_job_tenant_job;
DROP INDEX IF EXISTS trams.ix_tb_trams_expense_tenant_date;
DROP INDEX IF EXISTS trams.ix_tb_trams_expense_tenant_vehicle;
DROP INDEX IF EXISTS trams.ix_tb_trams_vehicle_tenant_created;
DROP INDEX IF EXISTS trams.ix_tb_trams_vehicle_tenant_status;
DROP INDEX IF EXISTS trams.ix_tb_trams_vehicle_tenant_number;
DROP INDEX IF EXISTS trams.ix_tb_trams_implement_asset_tenant_created;
DROP INDEX IF EXISTS trams.ix_tb_trams_rate_card_tenant_vehicle_impl;
DROP INDEX IF EXISTS trams.ix_tb_trams_account_number_tenant_user;
DROP INDEX IF EXISTS trams.ix_tb_trams_amount_tally_tenant_created;
DROP INDEX IF EXISTS trams.ix_tb_trams_salary_config_tenant_user;
DROP INDEX IF EXISTS trams.ix_tb_trams_maint_rec_tenant_service_date;
");
        }
    }
}
