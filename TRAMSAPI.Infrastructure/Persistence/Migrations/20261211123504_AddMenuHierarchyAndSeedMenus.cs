using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TRAMSAPI.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMenuHierarchyAndSeedMenus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "display_order",
                schema: "trams",
                table: "tb_trams_menu_master",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "is_system_menu",
                schema: "trams",
                table: "tb_trams_menu_master",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<long>(
                name: "parent_menu_id",
                schema: "trams",
                table: "tb_trams_menu_master",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tb_trams_menu_master_parent_menu_id",
                schema: "trams",
                table: "tb_trams_menu_master",
                column: "parent_menu_id");

            migrationBuilder.AddForeignKey(
                name: "FK_tb_trams_menu_master_tb_trams_menu_master_parent_menu_id",
                schema: "trams",
                table: "tb_trams_menu_master",
                column: "parent_menu_id",
                principalSchema: "trams",
                principalTable: "tb_trams_menu_master",
                principalColumn: "menu_id",
                onDelete: ReferentialAction.Restrict);

            // Idempotent seed upsert so pre-existing manual rows (actions 1..4, menus 1..6,
            // menu-actions 1..21, owner permissions 1..20) merge cleanly without PK/unique collisions.
            migrationBuilder.Sql(@"
INSERT INTO trams.tb_trams_action_master (action_id, action_name, description, is_active, created_at, created_by, is_delete)
VALUES
    (1, 'View',   'View access',        true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (2, 'Create', 'Create new record',  true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (3, 'Edit',   'Edit existing record', true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (4, 'Delete', 'Delete record',      true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false)
ON CONFLICT (action_id) DO UPDATE SET
    action_name = EXCLUDED.action_name,
    description = EXCLUDED.description,
    is_active   = EXCLUDED.is_active,
    is_delete   = false;

INSERT INTO trams.tb_trams_menu_master (menu_id, menu_name, menu_key, parent_menu_id, display_order, is_system_menu, is_active, created_at, created_by, is_delete)
VALUES
    (1,  'Dashboard',          'dashboard',     NULL, 1,  false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (2,  'Users & Access',     'settings',      NULL, 12, false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (3,  'Vehicles',           'vehicles',      NULL, 3,  false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (4,  'Jobs & Billing',     'jobs',          NULL, 6,  false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (5,  'Maintenance',        'maintenance',   NULL, 7,  false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (6,  'Expenses',           'expenses',      NULL, 8,  false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (7,  'Organizations',      'organizations', NULL, 2,  false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (8,  'Implements',         'implements',    NULL, 4,  false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (9,  'Drivers',            'drivers',       NULL, 5,  false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (10, 'Payroll & Accounts', 'financials',    NULL, 9,  false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (11, 'Reports',            'reports',       NULL, 10, false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (12, 'System Logs',        'audit_logs',    NULL, 11, false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false)
ON CONFLICT (menu_id) DO UPDATE SET
    menu_name      = EXCLUDED.menu_name,
    menu_key       = EXCLUDED.menu_key,
    parent_menu_id = EXCLUDED.parent_menu_id,
    display_order  = EXCLUDED.display_order,
    is_system_menu = EXCLUDED.is_system_menu,
    is_active      = EXCLUDED.is_active,
    is_delete      = false;

INSERT INTO trams.tb_trams_menu_master (menu_id, menu_name, menu_key, parent_menu_id, display_order, is_system_menu, is_active, created_at, created_by, is_delete)
VALUES
    (13, 'Vehicle Categories',     'vehicle_categories',         3,  1, false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (14, 'Vehicle Types',          'vehicle_types',              3,  2, false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (15, 'Vehicle Brands',         'vehicle_brands',             3,  3, false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (16, 'Fuel Types',             'fuel_types',                 3,  4, false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (17, 'Implementation Masters', 'implementation_masters',     8,  1, false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (18, 'Waiting Charges',        'waiting_charges',            4,  1, false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (19, 'Rate Cards',             'rate_cards',                 4,  2, false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (20, 'Job Payments',           'job_payments',               4,  3, false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (21, 'Maintenance Types',      'maintenance_types',          5,  1, false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (22, 'Expense Categories',     'expense_categories',         6,  1, false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (23, 'Salary Configs',         'salary_configs',             10, 1, false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (24, 'Bank Accounts',          'bank_accounts',              10, 2, false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (25, 'Vehicle Utilization',    'vehicle_utilization_report', 11, 1, false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (26, 'Driver Payroll',         'driver_payroll_report',      11, 2, false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (27, 'Data Audits',            'data_audits',                12, 1, true,  true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (28, 'UI Error Cache',         'client_error_cache',         12, 2, false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (29, 'Login History',          'login_history',              12, 3, false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (30, 'Table Catalog',          'table_catalog',              12, 4, false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (31, 'Roles',                  'roles',                      2,  1, false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (32, 'User Roles',             'user_roles',                 2,  2, false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (33, 'Role Permissions',       'role_permissions',           2,  3, false, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (34, 'Menus',                  'menus',                      2,  4, true,  true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (35, 'Actions',                'actions',                    2,  5, true,  true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (36, 'Menu Actions',           'menu_actions',               2,  6, true,  true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false)
ON CONFLICT (menu_id) DO UPDATE SET
    menu_name      = EXCLUDED.menu_name,
    menu_key       = EXCLUDED.menu_key,
    parent_menu_id = EXCLUDED.parent_menu_id,
    display_order  = EXCLUDED.display_order,
    is_system_menu = EXCLUDED.is_system_menu,
    is_active      = EXCLUDED.is_active,
    is_delete      = false;

INSERT INTO trams.tb_trams_menu_action_mapping (menu_action_mapping_id, menu_id, action_id, is_active, created_at, created_by, is_delete)
VALUES
    (1,   1,  1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (2,   2,  1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (3,   2,  2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (4,   2,  3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (5,   2,  4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (6,   3,  1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (7,   3,  2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (8,   3,  3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (9,   3,  4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (10,  4,  1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (11,  4,  2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (12,  4,  3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (13,  4,  4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (14,  5,  1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (15,  5,  2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (16,  5,  3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (17,  5,  4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (18,  6,  1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (19,  6,  2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (20,  6,  3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (21,  6,  4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (22,  7,  1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (23,  7,  2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (24,  7,  3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (25,  7,  4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (26,  8,  1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (27,  8,  2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (28,  8,  3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (29,  8,  4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (30,  9,  1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (31,  9,  2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (32,  9,  3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (33,  9,  4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (34,  10, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (35,  10, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (36,  10, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (37,  10, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (38,  11, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (39,  12, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (40,  13, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (41,  13, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (42,  13, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (43,  13, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (44,  14, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (45,  14, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (46,  14, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (47,  14, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (48,  15, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (49,  15, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (50,  15, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (51,  15, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (52,  16, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (53,  16, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (54,  16, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (55,  16, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (56,  17, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (57,  17, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (58,  17, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (59,  17, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (60,  18, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (61,  18, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (62,  18, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (63,  18, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (64,  19, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (65,  19, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (66,  19, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (67,  19, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (68,  20, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (69,  20, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (70,  20, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (71,  20, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (72,  21, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (73,  21, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (74,  21, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (75,  21, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (76,  22, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (77,  22, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (78,  22, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (79,  22, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (80,  23, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (81,  23, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (82,  23, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (83,  23, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (84,  24, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (85,  24, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (86,  24, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (87,  24, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (88,  25, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (89,  26, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (90,  27, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (91,  28, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (92,  28, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (93,  29, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (94,  30, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (95,  31, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (96,  31, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (97,  31, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (98,  31, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (99,  32, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (100, 32, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (101, 32, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (102, 32, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (103, 33, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (104, 33, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (105, 33, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (106, 33, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (107, 34, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (108, 34, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (109, 34, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (110, 34, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (111, 35, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (112, 35, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (113, 35, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (114, 35, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (115, 36, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (116, 36, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (117, 36, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (118, 36, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false)
ON CONFLICT (menu_action_mapping_id) DO UPDATE SET
    menu_id   = EXCLUDED.menu_id,
    action_id = EXCLUDED.action_id,
    is_active = EXCLUDED.is_active,
    is_delete = false;

DELETE FROM trams.tb_trams_access_permission_mapping
WHERE tenant_id = 1
  AND role_id = 2
  AND user_id IS NULL
  AND access_permission_id BETWEEN 1 AND 103;

INSERT INTO trams.tb_trams_access_permission_mapping (access_permission_id, tenant_id, role_id, user_id, menu_id, action_id, is_active, created_at, created_by, is_delete)
VALUES
    (1,   1, 2, NULL, 1,  1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (2,   1, 2, NULL, 2,  1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (3,   1, 2, NULL, 2,  2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (4,   1, 2, NULL, 2,  3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (5,   1, 2, NULL, 2,  4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (6,   1, 2, NULL, 3,  1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (7,   1, 2, NULL, 3,  2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (8,   1, 2, NULL, 3,  3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (9,   1, 2, NULL, 3,  4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (10,  1, 2, NULL, 4,  1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (11,  1, 2, NULL, 4,  2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (12,  1, 2, NULL, 4,  3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (13,  1, 2, NULL, 4,  4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (14,  1, 2, NULL, 5,  1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (15,  1, 2, NULL, 5,  2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (16,  1, 2, NULL, 5,  3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (17,  1, 2, NULL, 5,  4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (18,  1, 2, NULL, 6,  1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (19,  1, 2, NULL, 6,  2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (20,  1, 2, NULL, 6,  3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (21,  1, 2, NULL, 6,  4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (22,  1, 2, NULL, 7,  1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (23,  1, 2, NULL, 7,  3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (24,  1, 2, NULL, 8,  1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (25,  1, 2, NULL, 8,  2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (26,  1, 2, NULL, 8,  3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (27,  1, 2, NULL, 8,  4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (28,  1, 2, NULL, 9,  1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (29,  1, 2, NULL, 9,  2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (30,  1, 2, NULL, 9,  3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (31,  1, 2, NULL, 9,  4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (32,  1, 2, NULL, 10, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (33,  1, 2, NULL, 10, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (34,  1, 2, NULL, 10, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (35,  1, 2, NULL, 10, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (36,  1, 2, NULL, 11, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (37,  1, 2, NULL, 12, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (38,  1, 2, NULL, 13, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (39,  1, 2, NULL, 13, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (40,  1, 2, NULL, 13, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (41,  1, 2, NULL, 13, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (42,  1, 2, NULL, 14, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (43,  1, 2, NULL, 14, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (44,  1, 2, NULL, 14, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (45,  1, 2, NULL, 14, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (46,  1, 2, NULL, 15, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (47,  1, 2, NULL, 15, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (48,  1, 2, NULL, 15, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (49,  1, 2, NULL, 15, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (50,  1, 2, NULL, 16, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (51,  1, 2, NULL, 16, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (52,  1, 2, NULL, 16, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (53,  1, 2, NULL, 16, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (54,  1, 2, NULL, 17, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (55,  1, 2, NULL, 17, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (56,  1, 2, NULL, 17, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (57,  1, 2, NULL, 17, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (58,  1, 2, NULL, 18, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (59,  1, 2, NULL, 18, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (60,  1, 2, NULL, 18, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (61,  1, 2, NULL, 18, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (62,  1, 2, NULL, 19, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (63,  1, 2, NULL, 19, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (64,  1, 2, NULL, 19, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (65,  1, 2, NULL, 19, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (66,  1, 2, NULL, 20, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (67,  1, 2, NULL, 20, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (68,  1, 2, NULL, 20, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (69,  1, 2, NULL, 20, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (70,  1, 2, NULL, 21, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (71,  1, 2, NULL, 21, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (72,  1, 2, NULL, 21, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (73,  1, 2, NULL, 21, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (74,  1, 2, NULL, 22, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (75,  1, 2, NULL, 22, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (76,  1, 2, NULL, 22, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (77,  1, 2, NULL, 22, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (78,  1, 2, NULL, 23, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (79,  1, 2, NULL, 23, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (80,  1, 2, NULL, 23, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (81,  1, 2, NULL, 23, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (82,  1, 2, NULL, 24, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (83,  1, 2, NULL, 24, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (84,  1, 2, NULL, 24, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (85,  1, 2, NULL, 24, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (86,  1, 2, NULL, 25, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (87,  1, 2, NULL, 26, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (88,  1, 2, NULL, 28, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (89,  1, 2, NULL, 28, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (90,  1, 2, NULL, 29, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (91,  1, 2, NULL, 30, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (92,  1, 2, NULL, 31, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (93,  1, 2, NULL, 31, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (94,  1, 2, NULL, 31, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (95,  1, 2, NULL, 31, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (96,  1, 2, NULL, 32, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (97,  1, 2, NULL, 32, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (98,  1, 2, NULL, 32, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (99,  1, 2, NULL, 32, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (100, 1, 2, NULL, 33, 1, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (101, 1, 2, NULL, 33, 2, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (102, 1, 2, NULL, 33, 3, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false),
    (103, 1, 2, NULL, 33, 4, true, TIMESTAMPTZ '2026-01-01 00:00:00+00', NULL, false)
ON CONFLICT (access_permission_id) DO UPDATE SET
    tenant_id = EXCLUDED.tenant_id,
    role_id   = EXCLUDED.role_id,
    user_id   = EXCLUDED.user_id,
    menu_id   = EXCLUDED.menu_id,
    action_id = EXCLUDED.action_id,
    is_active = EXCLUDED.is_active,
    is_delete = false;

-- Synchronize sequence before inserting backfilled permissions for existing tenants.
SELECT setval(
    pg_get_serial_sequence('trams.tb_trams_access_permission_mapping', 'access_permission_id'),
    COALESCE((SELECT MAX(access_permission_id) FROM trams.tb_trams_access_permission_mapping), 1),
    true
);

INSERT INTO trams.tb_trams_access_permission_mapping (
    tenant_id, role_id, user_id, menu_id, action_id, is_active, created_at, is_delete
)
SELECT t.tenant_id,
       2,
       NULL,
       m.menu_id,
       mam.action_id,
       true,
       TIMESTAMPTZ '2026-01-01 00:00:00+00',
       false
FROM trams.tb_trams_tenant_master t
CROSS JOIN trams.tb_trams_menu_action_mapping mam
INNER JOIN trams.tb_trams_menu_master m ON m.menu_id = mam.menu_id
INNER JOIN trams.tb_trams_action_master a ON a.action_id = mam.action_id
WHERE t.is_delete = false
  AND t.tenant_id <> 1
  AND mam.is_delete = false AND mam.is_active = true
  AND m.is_delete = false AND m.is_active = true AND m.is_system_menu = false
  AND a.is_delete = false AND a.is_active = true
  AND (
      LOWER(m.menu_key) <> 'organizations'
      OR LOWER(a.action_name) IN ('view', 'edit')
  )
  AND NOT EXISTS (
      SELECT 1
      FROM trams.tb_trams_access_permission_mapping existing
      WHERE existing.tenant_id = t.tenant_id
        AND existing.role_id = 2
        AND existing.user_id IS NULL
        AND existing.menu_id = m.menu_id
        AND existing.action_id = mam.action_id
        AND existing.is_delete = false
  );

SELECT setval(
    pg_get_serial_sequence('trams.tb_trams_action_master', 'action_id'),
    COALESCE((SELECT MAX(action_id) FROM trams.tb_trams_action_master), 1),
    true
);
SELECT setval(
    pg_get_serial_sequence('trams.tb_trams_menu_master', 'menu_id'),
    COALESCE((SELECT MAX(menu_id) FROM trams.tb_trams_menu_master), 1),
    true
);
SELECT setval(
    pg_get_serial_sequence('trams.tb_trams_menu_action_mapping', 'menu_action_mapping_id'),
    COALESCE((SELECT MAX(menu_action_mapping_id) FROM trams.tb_trams_menu_action_mapping), 1),
    true
);
SELECT setval(
    pg_get_serial_sequence('trams.tb_trams_access_permission_mapping', 'access_permission_id'),
    COALESCE((SELECT MAX(access_permission_id) FROM trams.tb_trams_access_permission_mapping), 1),
    true
);
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tb_trams_menu_master_tb_trams_menu_master_parent_menu_id",
                schema: "trams",
                table: "tb_trams_menu_master");

            migrationBuilder.DropIndex(
                name: "IX_tb_trams_menu_master_parent_menu_id",
                schema: "trams",
                table: "tb_trams_menu_master");

            migrationBuilder.Sql(@"
DELETE FROM trams.tb_trams_access_permission_mapping
WHERE menu_id BETWEEN 7 AND 36
   OR access_permission_id BETWEEN 1 AND 103;

DELETE FROM trams.tb_trams_menu_action_mapping
WHERE menu_action_mapping_id BETWEEN 22 AND 118;

DELETE FROM trams.tb_trams_menu_master
WHERE menu_id BETWEEN 7 AND 36;
");

            migrationBuilder.DropColumn(
                name: "display_order",
                schema: "trams",
                table: "tb_trams_menu_master");

            migrationBuilder.DropColumn(
                name: "is_system_menu",
                schema: "trams",
                table: "tb_trams_menu_master");

            migrationBuilder.DropColumn(
                name: "parent_menu_id",
                schema: "trams",
                table: "tb_trams_menu_master");
        }
    }
}
