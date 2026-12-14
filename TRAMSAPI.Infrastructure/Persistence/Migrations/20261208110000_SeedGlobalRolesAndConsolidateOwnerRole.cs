using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TRAMSAPI.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedGlobalRolesAndConsolidateOwnerRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$
                DECLARE
                    v_new_id bigint;
                BEGIN
                    -- 1. Ensure RoleId = 1 is global Developer (System Role)
                    IF EXISTS (SELECT 1 FROM trams.tb_trams_role WHERE role_id = 1) THEN
                        UPDATE trams.tb_trams_role
                        SET tenant_id = 0,
                            role_name = 'Developer',
                            description = 'Developer with system administrative privileges',
                            is_system_role = TRUE,
                            is_active = TRUE,
                            is_delete = FALSE
                        WHERE role_id = 1;
                    ELSE
                        INSERT INTO trams.tb_trams_role (role_id, tenant_id, role_name, description, is_system_role, is_active, is_delete, created_at)
                        VALUES (1, 0, 'Developer', 'Developer with system administrative privileges', TRUE, TRUE, FALSE, TIMESTAMPTZ '2026-01-01 00:00:00Z');
                    END IF;

                    -- 2. Vacate RoleId = 2 if occupied by a non-Owner role
                    IF EXISTS (SELECT 1 FROM trams.tb_trams_role WHERE role_id = 2 AND LOWER(role_name) <> 'owner') THEN
                        INSERT INTO trams.tb_trams_role (tenant_id, role_name, description, is_system_role, is_active, is_delete, created_at, created_by)
                        SELECT tenant_id, role_name || '_tmp_' || role_id, description, is_system_role, is_active, is_delete, created_at, created_by
                        FROM trams.tb_trams_role WHERE role_id = 2
                        RETURNING role_id INTO v_new_id;

                        UPDATE trams.tb_trams_user_role_mapping SET role_id = v_new_id WHERE role_id = 2;
                        UPDATE trams.tb_trams_access_permission_mapping SET role_id = v_new_id WHERE role_id = 2;
                        DELETE FROM trams.tb_trams_role WHERE role_id = 2;
                        UPDATE trams.tb_trams_role SET role_name = REGEXP_REPLACE(role_name, '_tmp_2$', '') WHERE role_id = v_new_id;
                    END IF;

                    -- Temporarily mark any other global Owner row so (0, 'Owner') unique index is free
                    UPDATE trams.tb_trams_role
                    SET role_name = '__tmp_owner_' || role_id
                    WHERE tenant_id = 0 AND LOWER(role_name) = 'owner' AND role_id <> 2;

                    -- Ensure RoleId = 2 is shared global Owner (IsSystemRole = FALSE)
                    IF EXISTS (SELECT 1 FROM trams.tb_trams_role WHERE role_id = 2) THEN
                        UPDATE trams.tb_trams_role
                        SET tenant_id = 0,
                            role_name = 'Owner',
                            description = 'Primary owner of the registered organization',
                            is_system_role = FALSE,
                            is_active = TRUE,
                            is_delete = FALSE
                        WHERE role_id = 2;
                    ELSE
                        INSERT INTO trams.tb_trams_role (role_id, tenant_id, role_name, description, is_system_role, is_active, is_delete, created_at)
                        VALUES (2, 0, 'Owner', 'Primary owner of the registered organization', FALSE, TRUE, FALSE, TIMESTAMPTZ '2026-01-01 00:00:00Z');
                    END IF;

                    -- Re-point user_role_mapping and access_permission_mapping from per-tenant/duplicate Owner rows to RoleId = 2
                    DELETE FROM trams.tb_trams_user_role_mapping m
                    USING trams.tb_trams_role r
                    WHERE m.role_id = r.role_id
                      AND (LOWER(r.role_name) = 'owner' OR r.role_name LIKE '__tmp_owner_%')
                      AND r.role_id <> 2
                      AND EXISTS (
                          SELECT 1 FROM trams.tb_trams_user_role_mapping ex
                          WHERE ex.tenant_id = m.tenant_id AND ex.user_id = m.user_id AND ex.role_id = 2 AND ex.is_delete = FALSE
                      );

                    UPDATE trams.tb_trams_user_role_mapping m
                    SET role_id = 2
                    FROM trams.tb_trams_role r
                    WHERE m.role_id = r.role_id
                      AND (LOWER(r.role_name) = 'owner' OR r.role_name LIKE '__tmp_owner_%')
                      AND r.role_id <> 2;

                    DELETE FROM trams.tb_trams_access_permission_mapping p
                    USING trams.tb_trams_role r
                    WHERE p.role_id = r.role_id
                      AND (LOWER(r.role_name) = 'owner' OR r.role_name LIKE '__tmp_owner_%')
                      AND r.role_id <> 2
                      AND EXISTS (
                          SELECT 1 FROM trams.tb_trams_access_permission_mapping ex
                          WHERE ex.tenant_id = p.tenant_id AND ex.role_id = 2 AND ex.action_id = p.action_id AND ex.is_delete = FALSE
                      );

                    UPDATE trams.tb_trams_access_permission_mapping p
                    SET role_id = 2
                    FROM trams.tb_trams_role r
                    WHERE p.role_id = r.role_id
                      AND (LOWER(r.role_name) = 'owner' OR r.role_name LIKE '__tmp_owner_%')
                      AND r.role_id <> 2;

                    DELETE FROM trams.tb_trams_role
                    WHERE (LOWER(role_name) = 'owner' OR role_name LIKE '__tmp_owner_%')
                      AND role_id <> 2;

                    -- 3. Consolidate Client/Customer into RoleId = 3 (TenantId = 0, IsSystemRole = FALSE)
                    UPDATE trams.tb_trams_role
                    SET role_name = '__tmp_client_' || role_id
                    WHERE tenant_id = 0
                      AND LOWER(role_name) IN ('client/customer', 'client', 'customer')
                      AND role_id <> 3;

                    IF EXISTS (SELECT 1 FROM trams.tb_trams_role WHERE role_id = 3) THEN
                        IF EXISTS (SELECT 1 FROM trams.tb_trams_role WHERE role_id = 3 AND LOWER(role_name) NOT IN ('client/customer', 'client', 'customer')) THEN
                            INSERT INTO trams.tb_trams_role (tenant_id, role_name, description, is_system_role, is_active, is_delete, created_at, created_by)
                            SELECT tenant_id, role_name || '_tmp_' || role_id, description, is_system_role, is_active, is_delete, created_at, created_by
                            FROM trams.tb_trams_role WHERE role_id = 3
                            RETURNING role_id INTO v_new_id;

                            UPDATE trams.tb_trams_user_role_mapping SET role_id = v_new_id WHERE role_id = 3;
                            UPDATE trams.tb_trams_access_permission_mapping SET role_id = v_new_id WHERE role_id = 3;
                            DELETE FROM trams.tb_trams_role WHERE role_id = 3;
                            UPDATE trams.tb_trams_role SET role_name = REGEXP_REPLACE(role_name, '_tmp_3$', '') WHERE role_id = v_new_id;
                        END IF;
                    END IF;

                    IF EXISTS (SELECT 1 FROM trams.tb_trams_role WHERE role_id = 3) THEN
                        UPDATE trams.tb_trams_role
                        SET tenant_id = 0,
                            role_name = 'Client/Customer',
                            description = 'Client / Customer with portal access',
                            is_system_role = FALSE,
                            is_active = TRUE,
                            is_delete = FALSE
                        WHERE role_id = 3;
                    ELSE
                        INSERT INTO trams.tb_trams_role (role_id, tenant_id, role_name, description, is_system_role, is_active, is_delete, created_at)
                        VALUES (3, 0, 'Client/Customer', 'Client / Customer with portal access', FALSE, TRUE, FALSE, TIMESTAMPTZ '2026-01-01 00:00:00Z');
                    END IF;

                    DELETE FROM trams.tb_trams_user_role_mapping m
                    USING trams.tb_trams_role r
                    WHERE m.role_id = r.role_id
                      AND r.role_name LIKE '__tmp_client_%'
                      AND EXISTS (
                          SELECT 1 FROM trams.tb_trams_user_role_mapping ex
                          WHERE ex.tenant_id = m.tenant_id AND ex.user_id = m.user_id AND ex.role_id = 3 AND ex.is_delete = FALSE
                      );

                    UPDATE trams.tb_trams_user_role_mapping m
                    SET role_id = 3
                    FROM trams.tb_trams_role r
                    WHERE m.role_id = r.role_id AND r.role_name LIKE '__tmp_client_%';

                    DELETE FROM trams.tb_trams_access_permission_mapping p
                    USING trams.tb_trams_role r
                    WHERE p.role_id = r.role_id
                      AND r.role_name LIKE '__tmp_client_%'
                      AND EXISTS (
                          SELECT 1 FROM trams.tb_trams_access_permission_mapping ex
                          WHERE ex.tenant_id = p.tenant_id AND ex.role_id = 3 AND ex.action_id = p.action_id AND ex.is_delete = FALSE
                      );

                    UPDATE trams.tb_trams_access_permission_mapping p
                    SET role_id = 3
                    FROM trams.tb_trams_role r
                    WHERE p.role_id = r.role_id AND r.role_name LIKE '__tmp_client_%';

                    DELETE FROM trams.tb_trams_role WHERE role_name LIKE '__tmp_client_%';

                    -- 4. Consolidate Driver into RoleId = 4 (TenantId = 0, IsSystemRole = FALSE)
                    UPDATE trams.tb_trams_role
                    SET role_name = '__tmp_driver_' || role_id
                    WHERE tenant_id = 0
                      AND LOWER(role_name) = 'driver'
                      AND role_id <> 4;

                    IF EXISTS (SELECT 1 FROM trams.tb_trams_role WHERE role_id = 4) THEN
                        IF EXISTS (SELECT 1 FROM trams.tb_trams_role WHERE role_id = 4 AND LOWER(role_name) <> 'driver') THEN
                            INSERT INTO trams.tb_trams_role (tenant_id, role_name, description, is_system_role, is_active, is_delete, created_at, created_by)
                            SELECT tenant_id, role_name || '_tmp_' || role_id, description, is_system_role, is_active, is_delete, created_at, created_by
                            FROM trams.tb_trams_role WHERE role_id = 4
                            RETURNING role_id INTO v_new_id;

                            UPDATE trams.tb_trams_user_role_mapping SET role_id = v_new_id WHERE role_id = 4;
                            UPDATE trams.tb_trams_access_permission_mapping SET role_id = v_new_id WHERE role_id = 4;
                            DELETE FROM trams.tb_trams_role WHERE role_id = 4;
                            UPDATE trams.tb_trams_role SET role_name = REGEXP_REPLACE(role_name, '_tmp_4$', '') WHERE role_id = v_new_id;
                        END IF;
                    END IF;

                    IF EXISTS (SELECT 1 FROM trams.tb_trams_role WHERE role_id = 4) THEN
                        UPDATE trams.tb_trams_role
                        SET tenant_id = 0,
                            role_name = 'Driver',
                            description = 'Driver / Operator with trip portal access',
                            is_system_role = FALSE,
                            is_active = TRUE,
                            is_delete = FALSE
                        WHERE role_id = 4;
                    ELSE
                        INSERT INTO trams.tb_trams_role (role_id, tenant_id, role_name, description, is_system_role, is_active, is_delete, created_at)
                        VALUES (4, 0, 'Driver', 'Driver / Operator with trip portal access', FALSE, TRUE, FALSE, TIMESTAMPTZ '2026-01-01 00:00:00Z');
                    END IF;

                    DELETE FROM trams.tb_trams_user_role_mapping m
                    USING trams.tb_trams_role r
                    WHERE m.role_id = r.role_id
                      AND r.role_name LIKE '__tmp_driver_%'
                      AND EXISTS (
                          SELECT 1 FROM trams.tb_trams_user_role_mapping ex
                          WHERE ex.tenant_id = m.tenant_id AND ex.user_id = m.user_id AND ex.role_id = 4 AND ex.is_delete = FALSE
                      );

                    UPDATE trams.tb_trams_user_role_mapping m
                    SET role_id = 4
                    FROM trams.tb_trams_role r
                    WHERE m.role_id = r.role_id AND r.role_name LIKE '__tmp_driver_%';

                    DELETE FROM trams.tb_trams_access_permission_mapping p
                    USING trams.tb_trams_role r
                    WHERE p.role_id = r.role_id
                      AND r.role_name LIKE '__tmp_driver_%'
                      AND EXISTS (
                          SELECT 1 FROM trams.tb_trams_access_permission_mapping ex
                          WHERE ex.tenant_id = p.tenant_id AND ex.role_id = 4 AND ex.action_id = p.action_id AND ex.is_delete = FALSE
                      );

                    UPDATE trams.tb_trams_access_permission_mapping p
                    SET role_id = 4
                    FROM trams.tb_trams_role r
                    WHERE p.role_id = r.role_id AND r.role_name LIKE '__tmp_driver_%';

                    DELETE FROM trams.tb_trams_role WHERE role_name LIKE '__tmp_driver_%';

                    -- 5. Sync identity sequence
                    PERFORM setval(
                        pg_get_serial_sequence('trams.tb_trams_role', 'role_id'),
                        GREATEST((SELECT COALESCE(MAX(role_id), 1) FROM trams.tb_trams_role), 4)
                    );
                END $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "trams",
                table: "tb_trams_role",
                keyColumn: "role_id",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                schema: "trams",
                table: "tb_trams_role",
                keyColumn: "role_id",
                keyValue: 3L);

            migrationBuilder.DeleteData(
                schema: "trams",
                table: "tb_trams_role",
                keyColumn: "role_id",
                keyValue: 4L);
        }
    }
}
