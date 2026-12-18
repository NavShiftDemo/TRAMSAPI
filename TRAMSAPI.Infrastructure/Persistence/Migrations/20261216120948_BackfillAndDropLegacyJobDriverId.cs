using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TRAMSAPI.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class BackfillAndDropLegacyJobDriverId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DO $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM information_schema.columns
        WHERE table_schema = 'trams'
          AND table_name = 'tb_trams_job'
          AND column_name = 'driver_id'
    ) THEN
        INSERT INTO trams.tb_trams_job_crew_assignment (
            tenant_id,
            job_vehicle_log_id,
            user_id,
            crew_role_type,
            salary_config_id,
            earned_amount,
            bata_allowance,
            is_settled,
            created_at,
            created_by,
            is_delete
        )
        SELECT
            l.tenant_id,
            l.job_vehicle_log_id,
            j.driver_id,
            1,
            NULL,
            0,
            0,
            false,
            COALESCE(l.created_at, NOW()),
            l.created_by,
            false
        FROM trams.tb_trams_job_vehicle_log l
        INNER JOIN trams.tb_trams_job j ON j.job_id = l.job_id
        WHERE j.driver_id IS NOT NULL
          AND j.is_delete = false
          AND l.is_delete = false
          AND EXISTS (SELECT 1 FROM trams.tb_trams_user u WHERE u.user_id = j.driver_id)
          AND NOT EXISTS (
              SELECT 1
              FROM trams.tb_trams_job_crew_assignment c
              WHERE c.job_vehicle_log_id = l.job_vehicle_log_id
                AND c.is_delete = false
          );

        ALTER TABLE trams.tb_trams_job DROP CONSTRAINT IF EXISTS ""FK_tb_trams_job_tb_trams_user_driver_id"";
        DROP INDEX IF EXISTS trams.""IX_tb_trams_job_driver_id"";
        DROP INDEX IF EXISTS trams.ix_tb_trams_job_tenant_driver;
        ALTER TABLE trams.tb_trams_job DROP COLUMN IF EXISTS driver_id;
    END IF;
END $$;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Intentional no-op: legacy v1 driver_id column is superseded by tb_trams_job_crew_assignment.
        }
    }
}
