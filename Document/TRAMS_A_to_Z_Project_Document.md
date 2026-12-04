# TRAMS — Transport & Machinery Asset Management System
## A-to-Z Project, Product & Technical Specification Document (Management Edition)

**Document Version:** 1.0  
**Product Name:** TRAMS (NavShift Enterprise Fleet OS)  
**Target Audience:** Project Managers, Engineering Leads, Product Owners, QA, DevOps & Stakeholders  
**Repository Modules:** `TRAMSAPI` (`.NET 10.0` Backend Web API) & `TRAMSUI` (`React 18 + TypeScript + Vite` Frontend Web Application)  

---

## 1. Executive Summary

**TRAMS** (*Transport & Machinery Asset Management System*) is a multi-tenant, enterprise SaaS platform built for transport fleets, earthmoving equipment operators, logistics contractors, and vehicle rental/service organizations. It unifies company onboarding, vehicle and machinery master catalogs, driver management, rate cards, job dispatch, client invoicing and payment settlements, maintenance tracking, expense accounting, payroll reconciliation, analytical reporting, and full database audit/error telemetry into a single responsive web platform.

### Key Business Value
- **True Multi-Tenant SaaS Isolation:** Every organization operates within strict tenant data boundaries (`tenant_id` resolved from verified JWT claims), while shared system master records (`tenant_id = 0`) can be curated centrally by authorized system administrators.
- **End-to-End Trip-to-Ledger Traceability:** From rate card configuration and vehicle/implement dispatch (`JOB-...` keys) through partial/full payment collection, maintenance logs, operational expenses, and driver payroll tallying.
- **Zero-Blind-Spot Governance:** Automatic EF Core `DataAudit` capture records every `INSERT`, `UPDATE`, and `DELETE` diff at the database layer, while backend exception middleware and UI error caching route runtime errors into `tb_trams_error_log`.
- **Accessible Multilingual & Hands-Free UX:** Built-in support for **English**, **Tamil (`தமிழ்`)**, and **Hindi (`हिन्दी`)** with dynamic backend translation across tables and dropdowns, **5 selectable UI themes**, and **multilingual voice input** across forms, search bars, and dropdowns.

---

## 2. System Architecture & Technology Stack

### Technology Stack

| Layer | Technology / Package | Version / Purpose |
|---|---|---|
| **Backend Runtime** | `.NET` / `ASP.NET Core Web API` | `net10.0` (Clean Architecture: `Domain`, `Application`, `Infrastructure`, `Web`) |
| **Database** | `PostgreSQL` (Neon Cloud Pooler) | Hosted PostgreSQL under default schema `trams`, **32 domain tables** (`tb_trams_*`) |
| **ORM & Migrations** | `Entity Framework Core` + `Npgsql` | `10.0.0`, fluent configurations, automated soft-delete & `DataAudit` in `SaveChanges` |
| **Authentication & Security** | `JWT Bearer` + `BCrypt.Net-Next` | Signed JWT (`120 min` default expiry), BCrypt hashing (`4.2.0`), IP Rate Limiting |
| **Email / OTP Delivery** | `MailKit` (`5.0.0`) | Encrypted SMTP OTP verification for tenant onboarding and password recovery |
| **API Documentation** | `Swashbuckle.AspNetCore` / `OpenAPI` | Swagger UI with JWT Bearer security definition and `dd-MM-yyyy` `DateOnly` support |
| **Frontend Framework** | `React` + `TypeScript` + `Vite` | `React 18.3.1`, `TypeScript ~5.7.2`, `Vite 5.4.11` |
| **UI & Styling** | `Tailwind CSS` + `Lucide React` | Multi-theme CSS custom properties, responsive mobile cards + desktop tables |
| **State & HTTP Client** | `Zustand` (`5.0.3`) + `Axios` (`1.7.9`) | Auth, cache, toast, and preference stores; request/response interceptors |

### Solution Architecture Diagram

```mermaid
flowchart TB
    User["Users: Owners, Admins, Managers, Dispatchers, Drivers, System Developers"]
    SPA["TRAMSUI (React 18 + TypeScript + Vite)\nThemes | English/Tamil/Hindi | Voice Input | Tenant Switcher"]
    API["TRAMSAPI.Web (.NET 10 Web API)\nCORS -> GlobalExceptionMiddleware -> RateLimiter -> JWT Auth -> ActiveAccountValidationMiddleware"]
    APP["TRAMSAPI.Application\nServices, DTOs, Validators, ServiceResult<T>, Interfaces"]
    INFRA["TRAMSAPI.Infrastructure\nRepositories, MailKit OTP, TranslationService, JwtTokenGenerator"]
    DB["PostgreSQL (Schema: trams)\n32 tb_trams_* Tables + SaveChanges Soft-Delete & DataAudit"]
    EXT["External Integrations\nSMTP Server (OTP Emails) | Google Translate GTX Endpoint"]

    User --> SPA
    SPA -->|HTTPS / REST + Bearer JWT + X-Tenant-Id + Accept-Language| API
    API --> APP
    APP --> INFRA
    INFRA --> DB
    INFRA --> EXT
```

### Repository Structure
- **`TRAMSAPI/TRAMSAPI.Domain`**: Pure domain entities (`32` tables), base contracts (`ISoftDeletable`), and `10` domain enums stored as integers.
- **`TRAMSAPI/TRAMSAPI.Application`**: Business services (`20` service files), DTOs, caching keys, exception types, `ICurrentUser`, `ServiceResult<T>`, and DateOnly serialization helpers.
- **`TRAMSAPI/TRAMSAPI.Infrastructure`**: `ApplicationDbContext`, entity configurations (`IEntityTypeConfiguration<T>`), EF Core migrations, seed data (`TableListSeedData`, `UserSeedData`), repositories, `JwtTokenGenerator`, `EmailNotificationService`, and `TranslationService`.
- **`TRAMSAPI/TRAMSAPI.Web`**: `36` API controllers, `ApiControllerBase`, `CurrentUser`, `GlobalExceptionMiddleware`, `ActiveAccountValidationMiddleware`, Swagger setup, and `/api/health`.
- **`TRAMSUI/src`**: Modular React feature pages (`12` feature modules), shared `ui` & `common` component libraries, Zustand stores, service clients, route guards, i18n dictionary, and voice hooks.

---

## 3. Core Product Capabilities & Functional Modules (A to Z Execution Flow)

### 3.1 Organization Onboarding & Authentication
1. **Self-Service Organization Registration (`POST /api/tenant-registration`)**:
   - Registers a new `TenantMaster` record (auto-generating a 12-character unique `TenantCode`) and its initial Owner `User` account (`IsActive = false`).
   - Issues a 6-digit random numeric OTP hashed with BCrypt, valid for **5 minutes**, with a **60-second** resend cooldown and **3 max verification attempts**.
   - Email OTP verification (`POST /api/tenant-registration/verify-email`) activates both the tenant workspace and the owner account immediately.
2. **Secure Login & Session Lifecycle (`POST /api/auth/login`, `/logout`, `/me`)**:
   - Login endpoint is protected by the `LoginLimiter` fixed-window rate limiter (**5 attempts per minute per IP**, returning HTTP `429`).
   - Failed and successful logins/logouts are recorded in `tb_trams_user_login_history`.
   - Issues a JWT containing `user_id`, `tenant_id`, `is_system_user`, `tenant_code`, and active `Role` claims.
   - `ActiveAccountValidationMiddleware` validates on every authenticated request (backed by a **60-second `IMemoryCache` entry**) that neither the user nor their tenant has been deactivated or soft-deleted.
3. **Password Recovery & Authenticated Password Update**:
   - **Forgot Password Flow**: `POST /api/auth/forgot-password` -> `/api/auth/verify-otp` -> `/api/auth/reset-password` using `Purpose.RESET_PASSWORD` OTP validation.
   - **In-App Password Update**: Authenticated users can update their password via the header **Change Password** modal (`POST /api/auth/change-password`), which verifies the current password via BCrypt, enforces minimum 8-character password length, clears cached auth status, and updates the stored hash.

### 3.2 Role-Based Access Control (RBAC) & Governance
- **Management Roles Checked in UI Routing (`AppRoutes`)**: `Developer`, `Owner`, `Admin`, `Manager`, `Dispatcher`.
- **Driver Portal Routing (`/driver`)**: Accessible by `Driver` (as well as management roles).
- **Menu & Action Permissions**: Controlled via `tb_trams_menu_master`, `tb_trams_action_master`, `tb_trams_menu_action_mapping`, and `tb_trams_access_permission_mapping` (`/api/access-permissions/sync`).
- **System Protection Guardrails**: `ApplicationDbContext.ApplySoftDeleteRules()` explicitly blocks soft deletion of any `Role` with `IsSystemRole = true` or any `User` with `IsSystemUser = true`.

### 3.3 Vehicle Masters, Fleet & Implements
- **Hierarchical Vehicle Taxonomy**:
  - `VehicleCategory` (`/api/vehicle-master/vehicle-categories`)
  - `VehicleType` (`/api/vehicle-master/vehicle-types`)
  - `VehicleBrand` (`/api/vehicle-master/vehicle-brands`)
  - `FuelType` (`/api/vehicle-master/fuel-types`)
  - `Vehicle` (`/api/vehicle-master/vehicles`) supporting `OwnerShipType` (`Own`, `Rental`, `Lease`) and operational `Status` (`Active`, `Inactive`, `Maintenance`, `Available`, `Assigned`).
- **Implements & Attachments**:
  - `ImplementationMaster` (`/api/implementation-masters`) & `ImplementAsset` (`/api/implement-assets`) to manage attachments/equipment paired with vehicles.
- **Inline Select2 Auto-Creation & Tenant `0` Shared Masters**:
  - Dropdown fields support search filtering and inline creation (`onCreateOption`) so missing master values (for example, typing `"JCB"`) can be added directly into the master table without leaving the form.
  - Authorized `Developer` accounts can save master data either for a specific tenant or globally across all tenants (`TenantId = 0`).

### 3.4 Drivers & Operators
- Dedicated management of driver profiles via `/api/drivers`, extending user accounts in `tb_trams_driver_operator_detail` with license numbers, license expiry dates, license binary scans (`BYTEA`), badge numbers, and years of experience.

### 3.5 Operations: Rate Cards, Job Dispatch & Client Settlement
- **Rate Cards (`/api/rate-cards`)**: Defines pricing agreements per unit type (`UnitsType`: `Hours`, `Kilometers`, `Days`, `Feet`, `Back`).
- **Jobs & Trips (`/api/jobs`)**:
  - Assigns vehicle, implement, driver, customer/client details, and rate terms.
  - Generates structured **Job Keys** (`JOB-...`) on creation; `JobsPage` highlights newly created Job Keys in a banner with one-click copy functionality.
- **Additional Jobs (`/api/additional-jobs`)**: Tracks add-on work items linked to a primary job.
- **Job Payments (`/api/job-payments`)**: Tracks waiting charges, discounts, collected amounts, remaining balances, and `SettlementType` (`Fully_Paid = 1`, `Partially_Paid = 2`).
- **Dedicated Driver Portal (`/driver`)**: Focused layout (`DriverLayout`) showing operational jobs without administrative clutter.

### 3.6 Maintenance & Expense Management
- **Maintenance (`/api/maintenance-types`, `/api/vehicle-maintenance-records`)**: Tracks preventive and corrective servicing categories, service dates, costs, and vehicle service history.
- **Expenses (`/api/expense-categories`, `/api/expenses`)**:
  - Records both vehicle-linked expenses (optionally linked to a `VehicleMaintenanceRecord`) and general organization expenses, with payment modes, vendor names, and bill numbers.
  - `GET /api/expenses/summary` provides category-wise spend totals visualized on the Dashboard.

### 3.7 Financials, Payroll & Analytical Reporting
- **Financial Ledgers**:
  - `AccountNumber` (`/api/accounts`): Company/organization financial accounts.
  - `SalaryConfig` (`/api/salary-configs`): Configures driver/staff base pay and salary structure.
  - `AmountTally` (`/api/amount-tallies`): Records financial transactions categorized by `TransactionType` (`Salary = 1`, `Bonus = 2`, `Investment = 3`, `Withdrawal = 4`, `Fine = 5`, `Other = 6`).
- **Analytical Reports (`/api/reports/*`)**:
  - `GET /api/reports/dashboard`: Aggregate KPI totals (revenue, collected payments, expenses, counts).
  - `GET /api/reports/financial`: Paginated financial statement filterable by date range (`fromDate` / `toDate` formatted cleanly in `dd-MM-yyyy` / ISO normalization), search query, and settlement balance.
  - `GET /api/reports/vehicle-utilization`: Per-vehicle jobs count, revenue, expenses, maintenance count, and net profit.
  - `GET /api/reports/driver-payroll`: Per-driver configured salary, completed jobs, paid salary/bonuses, incentives, and deductions.

### 3.8 Cross-Cutting Governance: Data Audits, Error Logs & Tenant Switcher
- **Automatic Soft-Delete & DataAudit Interception**:
  - On every `SaveChanges` / `SaveChangesAsync`, `ApplicationDbContext` converts physical deletes on `ISoftDeletable` entities into `is_delete = true` (and `VehicleMasterStatus.Deleted` on vehicle master tables) and writes `DataAudit` entries containing table name, record PK, `AuditActionType` (`INSERT`, `UPDATE`, `DELETE`), changed column names, `old_values` JSON, and `new_values` JSON. Sensitive columns (`PasswordHash`, `ProfileImage`, `OtpHash`) are excluded from audit payloads.
- **Strict `DataAudit` Access Control**:
  - Access to `Data Audits` (`/api/system/data-audits` and UI `Data Audits` tab) is enforced on **both API and UI** strictly for users with `IsSystemUser == true`, `IsActive == true`, `!IsDelete`, and an active `Developer` role (`403 Forbidden` returned to all non-system or non-Developer accounts).
- **Cross-Tenant Switcher for Active System Developers**:
  - Verified active system `Developer` users see a **Tenant Switcher** in the header bar allowing them to switch between:
    - Home/Default Tenant
    - `All Tenants (System)` (`X-Tenant-Id: 0` for system-wide logs/audits & global Tenant `0` master data)
    - Any specific registered tenant (`X-Tenant-Id: <id>`), which invalidates frontend caches, attaches `X-Tenant-Id` on all API calls, and refreshes active tables/reports immediately against that tenant.
- **Error Telemetry (`API` + `UI Cache`)**:
  - Unhandled backend exceptions are logged into `tb_trams_error_log` via `GlobalExceptionMiddleware` and returned as standardized JSON `ApiResponse.Fail(...)` messages.
  - Frontend runtime, render (`ErrorBoundary`), and API failures are captured by `errorLogger.service.ts`, cached locally in `localStorage` if offline, and synced via `POST /api/system/error-logs/client`.

### 3.9 Multilingual Auto-Translation, Multiple Themes & Voice Input
- **Languages (`English`, `தமிழ்`, `हिन्दी`)**:
  - Controlled from the header language switcher (`PreferenceControls`) and stored in `localStorage`.
  - UI chrome (menus, headers, buttons, tabs, badges, empty states, pagination) uses zero-latency local dictionary mappings in `translations.ts`.
  - Dynamic table cell strings and dropdown option labels (`Select` options preserve numeric IDs while translating display labels) batch through `POST /api/system/translate` with `IMemoryCache` (24-hour TTL) and `localStorage` caching. Records entered in English, Tamil, or Hindi automatically display in the viewer's selected language.
- **Themes (5 Enterprise Palettes)**:
  - Users can switch at any time between **Midnight Indigo** (default), **Ocean Teal**, **Royal Violet**, **Warm Amber**, and **Dark Obsidian** via CSS variables in `index.css`.
- **Voice Input on Form Fields & Search Bars**:
  - Uses the browser Web Speech API (`SpeechRecognition` / `webkitSpeechRecognition`) via `useVoiceInput`, with selectable speech language (`Auto`, `en-IN`, `ta-IN`, `hi-IN`).
  - Integrated into text/search `Input`, `Textarea`, `Select` filter/create inputs, and `DataTable` search bars (automatically omitted on password, date, file, and disabled fields).

---

## 4. End-to-End Business Workflows

```mermaid
flowchart LR
    A["1. Tenant Registers\n/api/tenant-registration"] --> B["2. Email 6-Digit OTP Verified\nWorkspace & Owner Activated"]
    B --> C["3. Masters & Fleet Setup\nCategories, Types, Brands, Fuel, Vehicles, Implements"]
    C --> D["4. People & Pricing\nDrivers + Salary Configs + Rate Cards"]
    D --> E["5. Job Dispatch\nJob Created -> JOB-Key Generated"]
    E --> F["6. Execution & Billing\nAdditional Jobs + Job Payments + Settlement Status"]
    F --> G["7. Fleet Care & Finance\nMaintenance Records + Expenses + Amount Tallies"]
    G --> H["8. Reports & Governance\nUtilization, Financial, Payroll Reports + Audits & Error Logs"]
```

---

## 5. Complete Database Schema Reference (32 Tables in PostgreSQL `trams` Schema)

All tables use lowercase snake_case naming with prefix `tb_trams_`, integer-backed enums (`.HasConversion<int>()`), and are registered in `tb_trams_table_list` (`TableListSeedData`).

### Domain 1: Multi-Tenancy, Identity & RBAC (11 Tables)
| # | Entity Class | PostgreSQL Table Name | Purpose |
|---|---|---|---|
| 1 | `TenantMaster` | `tb_trams_tenant_master` | Registered organizations (`tenant_code`, business contact, active status) |
| 2 | `User` | `tb_trams_user` | User accounts, BCrypt `password_hash`, `is_system_user`, binary profile image |
| 3 | `Role` | `tb_trams_role` | Tenant/global RBAC roles including seeded system `Developer` role |
| 4 | `UserRoleMapping` | `tb_trams_user_role_mapping` | Many-to-many assignment between users and roles |
| 5 | `DriverOperatorDetail` | `tb_trams_driver_operator_detail` | Driver/operator license metadata, expiry, badge, experience |
| 6 | `MenuMaster` | `tb_trams_menu_master` | Application menu hierarchy and routes |
| 7 | `ActionMaster` | `tb_trams_action_master` | Granular permission actions (Create, Read, Update, Delete, etc.) |
| 8 | `AccessPermissionMapping` | `tb_trams_access_permission_mapping` | Role/User permissions mapped to menu actions |
| 9 | `UserLoginHistory` | `tb_trams_user_login_history` | Login, Logout, and Failed Login audit telemetry (`ip_address`, `device_info`) |
| 10 | `UserOtpVerification` | `tb_trams_user_otp_verification` | Encrypted OTP hashes for email verification and password reset |
| 11 | `MenuActionMapping` | `tb_trams_menu_action_mapping` | Valid actions associated with each menu module |

### Domain 2: Vehicle & Implement Asset Masters (7 Tables)
| # | Entity Class | PostgreSQL Table Name | Purpose |
|---|---|---|---|
| 12 | `VehicleCategory` | `tb_trams_vehicle_category` | High-level vehicle/machinery classifications |
| 13 | `VehicleType` | `tb_trams_vehicle_type` | Specific vehicle/machine types (supports inline UI auto-add) |
| 14 | `VehicleBrand` | `tb_trams_vehicle_brand` | Manufacturer/brand catalog |
| 15 | `FuelType` | `tb_trams_fuel_type` | Fuel specifications (Diesel, Petrol, Electric, etc.) |
| 16 | `Vehicle` | `tb_trams_vehicle` | Registered fleet assets with ownership & availability status |
| 17 | `ImplementationMaster` | `tb_trams_implementation_master` | Implement/attachment master definitions |
| 18 | `ImplementAsset` | `tb_trams_implement_asset` | Physical implement units tracked per tenant |

### Domain 3: Maintenance & Expenses (4 Tables)
| # | Entity Class | PostgreSQL Table Name | Purpose |
|---|---|---|---|
| 19 | `MaintenanceType` | `tb_trams_maintenance_type` | Types of servicing/repairs |
| 20 | `VehicleMaintenanceRecord` | `tb_trams_vehicle_maintenance_record` | Scheduled/completed servicing history & costs |
| 21 | `ExpenseCategory` | `tb_trams_expense_category` | Expense classifications |
| 22 | `Expense` | `tb_trams_expense` | Vehicle-level & company operational expenditures |

### Domain 4: Operations, Billing & Financials (7 Tables)
| # | Entity Class | PostgreSQL Table Name | Purpose |
|---|---|---|---|
| 23 | `RateCard` | `tb_trams_rate_card` | Unit-based pricing templates (`Hours`, `Kilometers`, `Days`, `Feet`, `Back`) |
| 24 | `Job` | `tb_trams_job` | Dispatched trips/jobs with unique `JobKey` |
| 25 | `AdditionalJob` | `tb_trams_additional_job` | Supplementary billable work attached to jobs |
| 26 | `JobPayment` | `tb_trams_job_payment` | Collections, discounts, waiting charges & settlement tracking |
| 27 | `AccountNumber` | `tb_trams_account_number` | Organization financial/bank accounts |
| 28 | `AmountTally` | `tb_trams_amount_tally` | Ledger entries (`Salary`, `Bonus`, `Investment`, `Withdrawal`, `Fine`, `Other`) |
| 29 | `SalaryConfig` | `tb_trams_salary_config` | Driver/staff salary rules |

### Domain 5: System Catalog, Auditing & Error Telemetry (3 Tables)
| # | Entity Class | PostgreSQL Table Name | Purpose |
|---|---|---|---|
| 30 | `TableList` | `tb_trams_table_list` | Master directory of all 32 PostgreSQL tables |
| 31 | `DataAudit` | `tb_trams_data_audit` | Row-level `INSERT`/`UPDATE`/`DELETE` JSON diff history |
| 32 | `ErrorLog` | `tb_trams_error_log` | Unified backend & client UI error telemetry store |

### Migration History (`TRAMSAPI.Infrastructure/Persistence/Migrations`)
1. `20261130092340_InitialCreate` — Initial 32-table `trams` schema and base seed data
2. `20261130105002_VehicleMasterStatus` — Added `VehicleMasterStatus` lifecycle support (`Inactive`, `Active`, `Deleted`)
3. `20261130115150_AddSoftDeleteAndSystemRole` — Soft-delete columns (`is_delete`) and `IsSystemRole` / `IsSystemUser` guards
4. `20261203084504_RenameUserProfileImageColumn` — Renamed/aligned `tb_trams_user` profile image schema

---

## 6. Backend API Controller Catalog (36 Controllers)

All endpoints (except `[AllowAnonymous]` onboarding, auth recovery, client error logging, translation, and `/api/health`) require a valid `Authorization: Bearer <token>` header and return uniform `ApiResponse<T>` JSON envelopes (`success`, `statusCode`, `message`, `data`, `errors`, `traceId`, `timestamp`). Lists return `PagedResultDto<T>` (`items`, `totalCount`, `pageNumber`, `pageSize`, `totalPages`).

| Module | Controller | Base Route | Supported HTTP Endpoints |
|---|---|---|---|
| **Health** | Minimal API (`Program.cs`) | `/api/health` | `GET` (DB connectivity, table count & seed admin check) |
| **Auth** | `AuthController` | `api/auth` | `POST login`, `POST logout`, `GET me`, `POST forgot-password`, `POST verify-otp`, `POST reset-password`, `POST change-password` |
| **Onboarding** | `TenantRegistrationController` | `api/tenant-registration` | `POST /`, `POST verify-email`, `POST resend-otp` |
| **Identity** | `TenantsController` | `api/tenants` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| **Identity** | `UsersController` | `api/users` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| **Identity** | `DriversController` | `api/drivers` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| **Identity / RBAC** | `RolesController` | `api/roles` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` *(note: `RoleController` also exposes `PATCH {id}/status` on `api/roles`)* |
| **Identity / RBAC** | `UserRolesController` | `api/user-roles` | `GET`, `POST`, `PATCH {id}/status`, `DELETE {id}` |
| **RBAC** | `MenuController` | `api/menus` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `PATCH {id}/status`, `DELETE {id}` |
| **RBAC** | `ActionsController` | `api/actions` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| **RBAC** | `MenuActionsController` | `api/menu-actions` | `GET`, `POST`, `PATCH {id}/status`, `DELETE {id}` |
| **RBAC** | `AccessPermissionsController` | `api/access-permissions` | `GET`, `POST`, `POST sync`, `PATCH {id}/status`, `DELETE {id}` |
| **Vehicle Master** | `VehicleCategoriesController` | `api/vehicle-master/vehicle-categories` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| **Vehicle Master** | `VehicleTypesController` | `api/vehicle-master/vehicle-types` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| **Vehicle Master** | `VehicleBrandsController` | `api/vehicle-master/vehicle-brands` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| **Vehicle Master** | `FuelTypesController` | `api/vehicle-master/fuel-types` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| **Fleet** | `VehiclesController` | `api/vehicle-master/vehicles` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| **Implements** | `ImplementationMastersController` | `api/implementation-masters` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| **Implements** | `ImplementAssetsController` | `api/implement-assets` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| **Maintenance** | `MaintenanceTypesController` | `api/maintenance-types` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| **Maintenance** | `VehicleMaintenanceRecordsController` | `api/vehicle-maintenance-records` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| **Expenses** | `ExpenseCategoriesController` | `api/expense-categories` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| **Expenses** | `ExpensesController` | `api/expenses` | `GET`, `GET summary`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| **Operations** | `RateCardsController` | `api/rate-cards` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| **Operations** | `JobsController` | `api/jobs` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| **Operations** | `AdditionalJobsController` | `api/additional-jobs` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| **Operations** | `JobPaymentsController` | `api/job-payments` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| **Financials** | `AccountNumbersController` | `api/accounts` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| **Financials** | `SalaryConfigsController` | `api/salary-configs` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| **Financials** | `AmountTalliesController` | `api/amount-tallies` | `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}` |
| **Reports** | `ReportsController` | `api/reports` | `GET dashboard`, `GET financial`, `GET vehicle-utilization`, `GET driver-payroll` |
| **System Logs** | `DataAuditsController` | `api/system/data-audits` | `GET`, `GET {id}` *(Strictly active `IsSystemUser && Developer` only)* |
| **System Logs** | `ErrorLogsController` | `api/system/error-logs` | `GET`, `GET {id}`, `POST client` (`AllowAnonymous`) |
| **System Logs** | `LoginHistoriesController` | `api/system/login-histories` | `GET` |
| **System Catalog** | `TablesController` | `api/system/tables` | `GET` |
| **Localization** | `TranslationController` | `api/system/translate` | `POST` (`AllowAnonymous` batch translation) |

---

## 7. Frontend Architecture (`TRAMSUI`)

### Route Map & Layouts (`AppRoutes.tsx`)
| Route Path | Feature Page | Access Guard / Layout |
|---|---|---|
| `/login` | `LoginPage` | Public (`AuthLayout` + `Navbar`) |
| `/register` | `RegisterPage` | Public (`AuthLayout` — Org onboarding + OTP verification) |
| `/forgot-password` | `ForgotPasswordPage` | Public (`AuthLayout` — Email OTP recovery) |
| `/` | `DashboardPage` | `DashboardLayout` (`Developer`, `Owner`, `Admin`, `Manager`, `Dispatcher`) |
| `/organizations` | `OrganizationsPage` | `DashboardLayout` |
| `/vehicles` | `VehiclesPage` | `DashboardLayout` (Vehicles + Category/Type/Brand/Fuel Master tabs) |
| `/implements` | `ImplementsPage` | `DashboardLayout` |
| `/drivers` | `DriversPage` | `DashboardLayout` |
| `/jobs` | `JobsPage` | `DashboardLayout` (Jobs, Rate Cards, Additional Jobs, Payments) |
| `/maintenance` | `MaintenancePage` | `DashboardLayout` |
| `/expenses` | `ExpensesPage` | `DashboardLayout` |
| `/financials` | `FinancialsPage` | `DashboardLayout` |
| `/reports` | `ReportsPage` | `DashboardLayout` |
| `/audit-logs` | `AuditLogsPage` | `DashboardLayout` (`Data Audits` tab visible **only** to active system `Developer`) |
| `/settings` | `SettingsPage` | `DashboardLayout` (Users, Roles, User Roles & RBAC permissions) |
| `/driver` | `JobsPage` | `DriverLayout` (`Driver` + management roles) |

### Reusable UI & Infrastructure Modules
- **Zustand Stores (`src/store/`)**: `authStore.ts` (JWT session, active tenant switcher state), `cacheStore.ts` (lookup memoization & invalidation), `preferencesStore.ts` (theme, language, voice language), `toastStore.ts`.
- **Shared Components (`src/components/`)**:
  - `DataTable`: Mobile card list (`< 768px`) + responsive horizontal table (`>= 768px`), pagination (`10/20/50/100`), debounced voice-enabled search, and recursive node text translation.
  - `CrudPanel`: Schema-driven Create/Edit modals, delete confirmations, DatePicker, Select2 (`onCreateOption`), and optional global Tenant `0` master toggle.
  - `Select`: Portal floating dropdown, keyboard navigation, inline master creation, batch label translation, and voice search.
  - `Input` / `Textarea`: Integrated voice recognition button (`ta-IN`, `hi-IN`, `en-IN`), localized labels/placeholders.
  - `PreferenceControls`: Header toolbar hosting Tenant Switcher (for active system Developers), Language selector, Theme + Voice settings popover, and Change Password modal.

---

## 8. Security, Caching & Reliability Highlights

1. **Tenant Context Integrity:** Non-Developer users cannot pass arbitrary `tenantId` query parameters or `X-Tenant-Id` headers — `ApiControllerBase` enforces HTTP `403 Forbidden` whenever a requested tenant differs from JWT `tenant_id`.
2. **Real-Time Revocation Defense:** `ActiveAccountValidationMiddleware` rejects requests from deactivated or deleted users/tenants within at most 60 seconds (or immediately upon password reset/change cache eviction).
3. **Brute-Force Rate Limiting:** `/api/auth/login` limits to **5 requests per minute per IP**.
4. **Uniform Error Responses:** Both unhandled exceptions (`GlobalExceptionMiddleware`), model state validation failures, HTTP 401/403 challenges, and status code pages return consistent JSON payloads traceable by `TraceId`.
5. **Sensitive Audit Redaction:** Password hashes, OTP hashes, and binary profile images are stripped before any `DataAudit` diff is serialized.
6. **Production Note — Seed Account & Secrets:** Seed migration data defines an initial active system Developer account (`admin123@gmail.com` / default seed password `Admin`, `TenantId = 1`). Before deploying to any staging/production environment, rotate the seeded admin password immediately via **Change Password**, move `ConnectionStrings`, `JwtSettings:Secret`, and `SmtpSettings` out of committed `appsettings.json` into environment variables or secret vaults, and restrict `Cors:AllowedOrigins` to explicit production domains.

---

## 9. Build, Database & Runbook Commands

### Backend (`TRAMSAPI`)
```powershell
# Restore & compile Release build
dotnet build "D:\workspace\NavShift\TRAMSAPI\TRAMSAPI.sln" -c Release

# Run API locally
dotnet run --project "D:\workspace\NavShift\TRAMSAPI\TRAMSAPI.Web\TRAMSAPI.Web.csproj"

# Add a new EF Core migration (run from D:\workspace\NavShift\TRAMSAPI)
dotnet ef migrations add <MigrationName> --project TRAMSAPI.Infrastructure --startup-project TRAMSAPI.Web --output-dir Persistence/Migrations

# Apply migrations to PostgreSQL
dotnet ef database update --project TRAMSAPI.Infrastructure --startup-project TRAMSAPI.Web
```

### Frontend (`TRAMSUI`)
```powershell
# Install dependencies
npm install

# Run local development server (Vite)
npm run dev

# Type-check & build production bundle
npm run build
```

---

## 10. Product & Engineering Glossary (A–Z)

| Letter | Term | Description in TRAMS |
|---|---|---|
| **A** | **Audit Trail (`DataAudit`)** | Automated row-level JSON change history stored in `tb_trams_data_audit`, accessible strictly to active system `Developer` accounts. |
| **B** | **BCrypt Hashing** | Password and OTP hashing mechanism (`BCrypt.Net-Next`) preventing plain-text credential exposure. |
| **C** | **Clean Architecture** | 4-project backend split (`Domain`, `Application`, `Infrastructure`, `Web`) separating core rules from DB/HTTP transport. |
| **D** | **Driver Portal (`/driver`)** | Simplified operational interface for drivers to track assigned jobs cleanly. |
| **E** | **Error Telemetry (`ErrorLog`)** | Dual backend (`GlobalExceptionMiddleware`) + UI (`localStorage` synced) error log stored in `tb_trams_error_log`. |
| **F** | **Financials & Amount Tally** | Financial accounts, salary rules, and typed transactions (`Salary`, `Bonus`, `Investment`, `Withdrawal`, `Fine`, `Other`). |
| **G** | **Global Master (`TenantId = 0`)** | System-wide shared master records (e.g., fuel types, expense categories) created/managed by system Developers and readable across tenants. |
| **H** | **Health Endpoint (`/api/health`)** | Diagnostic route checking PostgreSQL connectivity and seeded table counts. |
| **I** | **Implements (`ImplementAsset`)** | Machinery attachments tracked under `ImplementationMaster` and assignable during jobs. |
| **J** | **Job Key (`JOB-...`)** | Server-generated job identifier produced upon dispatch creation for client billing and payment reconciliation. |
| **K** | **KPI Dashboard** | Executive dashboard displaying revenue, collections, expenses, and category breakdowns. |
| **L** | **Login History** | IP, timestamp, and user-agent tracking of `LOGIN`, `LOGOUT`, and `FAILED_LOGIN` events. |
| **M** | **Multilingual Translation** | English, Tamil (`தமிழ்`), and Hindi (`हिन्दी`) UI localization plus automatic backend batch translation (`POST /api/system/translate`) of user data & dropdowns. |
| **N** | **Neon PostgreSQL (`trams` schema)** | Cloud-hosted PostgreSQL database housing all 32 `tb_trams_*` tables. |
| **O** | **OTP Onboarding** | 6-digit email verification workflow required to activate newly registered organizations and recover forgotten passwords. |
| **P** | **Paged Results (`PagedResultDto<T>`)** | Standardized server pagination contract applied across tables and reports. |
| **Q** | **Query Tenant Scoping** | Strict enforcement preventing non-Developer users from querying or mutating data belonging to other tenants. |
| **R** | **Rate Cards & RBAC** | Configurable unit pricing (`Hours`, `Kilometers`, `Days`, `Feet`, `Back`) and Menu/Action permission matrices. |
| **S** | **Select2 Creatable Dropdowns** | Searchable dropdowns with voice input and inline master-table creation (`onCreateOption`). |
| **T** | **Themes & Tenant Switcher** | 5 selectable UI palettes (`Midnight Indigo`, `Ocean Teal`, `Royal Violet`, `Warm Amber`, `Dark Obsidian`) + header `X-Tenant-Id` switcher for active system Developers. |
| **U** | **UtcNow Auditing** | Standardized UTC timestamps across creation, OTP expiration, login history, error logs, and audit events. |
| **V** | **Voice Input** | Browser Speech Recognition microphone buttons across form inputs, textareas, dropdown filters, and table searches in `en-IN`, `ta-IN`, and `hi-IN`. |
| **W** | **Workflow Settlement** | Client job billing reconciliation tracking waiting charges, discounts, collected amounts, and `Fully Paid` vs `Partially Paid` balances. |
| **X** | **`X-Tenant-Id` Header** | Request header sent by active system Developer sessions to switch inspection/operation scope (`0` = All Tenants or specific Tenant ID). |
| **Y** | **Years of Experience & Driver Compliance** | Driver profile fields (`experience_years`, `license_number`, `license_expiry_date`, `badge_number`) tracked in `tb_trams_driver_operator_detail`. |
| **Z** | **Zustand Stores** | Lightweight reactive client stores (`authStore`, `cacheStore`, `preferencesStore`, `toastStore`) coordinating UI state and cache invalidation. |
