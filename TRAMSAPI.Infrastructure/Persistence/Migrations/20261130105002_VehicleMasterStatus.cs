using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TRAMSAPI.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class VehicleMasterStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            foreach (var tableName in new[]
            {
                "tb_trams_vehicle_type",
                "tb_trams_vehicle_category",
                "tb_trams_vehicle_brand",
                "tb_trams_fuel_type"
            })
            {
                migrationBuilder.Sql($"""
                    ALTER TABLE "trams"."{tableName}" ALTER COLUMN "is_active" DROP DEFAULT;
                    ALTER TABLE "trams"."{tableName}" ALTER COLUMN "is_active" TYPE integer
                        USING CASE WHEN "is_active" THEN 1 ELSE 0 END;
                    ALTER TABLE "trams"."{tableName}" RENAME COLUMN "is_active" TO "status";
                    ALTER TABLE "trams"."{tableName}" ALTER COLUMN "status" SET DEFAULT 1;
                    """);
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            foreach (var tableName in new[]
            {
                "tb_trams_vehicle_type",
                "tb_trams_vehicle_category",
                "tb_trams_vehicle_brand",
                "tb_trams_fuel_type"
            })
            {
                migrationBuilder.Sql($"""
                    ALTER TABLE "trams"."{tableName}" ALTER COLUMN "status" DROP DEFAULT;
                    ALTER TABLE "trams"."{tableName}" ALTER COLUMN "status" TYPE boolean
                        USING "status" = 1;
                    ALTER TABLE "trams"."{tableName}" RENAME COLUMN "status" TO "is_active";
                    ALTER TABLE "trams"."{tableName}" ALTER COLUMN "is_active" SET DEFAULT TRUE;
                    """);
            }
        }
    }
}
