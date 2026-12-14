# TRAMS — API Layers, Folder Structure & How Everything Connects

**Document Version:** 1.0  
**Scope:** Complete layer architecture, folder structure, dependency wiring, request lifecycle, and module-by-module cross-layer mapping across **`TRAMSAPI`** (`.NET 10.0`) and **`TRAMSUI`** (`React 18 + TypeScript + Vite`).

---

## 1. Architecture Overview & Layer Dependency Graph

`TRAMSAPI` follows **Clean Architecture** split into **4 .NET projects**, paired with the **`TRAMSUI`** SPA frontend and **PostgreSQL (`trams` schema)**.  
Dependencies strictly point **inward** toward `TRAMSAPI.Domain`: outer layers depend on inner layers, while `TRAMSAPI.Domain` has zero project dependencies.

```mermaid
flowchart TB
    subgraph UI["Frontend Layer — TRAMSUI (React 18 + Vite + TypeScript)"]
        UI_PAGES["Feature Pages & CrudPanel\n(src/features/*, src/components/*)"]
        UI_STORES["Zustand Stores\n(authStore, cacheStore, preferencesStore, toastStore)"]
        UI_SVC["API Clients & Error Logger\n(src/services/api.ts, crud.service.ts, modules.service.ts, errorLogger.service.ts)"]
        UI_PROXY["Dev / Preview Proxy (vite.config.ts)"]
    end

    subgraph WEB["Presentation / Host Layer — TRAMSAPI.Web"]
        PROG["Program.cs (Middleware Pipeline, Auth, Rate Limiter, Swagger, /api/health)"]
        MW["Middleware\n(GlobalExceptionMiddleware, ActiveAccountValidationMiddleware)"]
        CTRL_BASE["ApiControllerBase + CurrentUser (JWT Claims & Tenant Enforcement)"]
        CTRL["35 API Controllers (Controllers/*)"]
    end

    subgraph APP["Application Layer — TRAMSAPI.Application"]
        APP_DI["DependencyInjection.AddApplicationServices()"]
        APP_INT["Repository & Service Interfaces (Interfaces/*)"]
        APP_DTO["DTOs, ApiResponse<T>, PagedResultDto<T>, ServiceResult<T>"]
        APP_SVC["Business Services + BaseService (Services/*)"]
    end

    subgraph INFRA["Infrastructure Layer — TRAMSAPI.Infrastructure"]
        INFRA_DI["DependencyInjection.AddInfrastructureServices()"]
        DBCTX["ApplicationDbContext (Soft-Delete + DataAudit Interception)"]
        CFG["32 Fluent Entity Configurations + Seeds + 6 Migrations"]
        REPO["18 Repository Classes (Repositories/*)"]
        EXT_SVC["JwtTokenGenerator, EmailNotificationService, TranslationService"]
    end

    subgraph DOM["Core Domain Layer — TRAMSAPI.Domain"]
        ENT["32 Domain Entities + ISoftDeletable"]
        ENUM["10 Domain Enums (int-backed)"]
    end

    PG[("PostgreSQL Database\nSchema: trams (32 tb_trams_* tables)")]
    EXT["External Services\nSMTP (MailKit) | Google Translate GTX"]

    UI_PAGES --> UI_STORES
    UI_PAGES --> UI_SVC
    UI_SVC --> UI_PROXY
    UI_PROXY -->|HTTP/HTTPS JSON + Bearer JWT + X-Tenant-Id| PROG

    PROG --> MW --> CTRL --> CTRL_BASE
    CTRL --> APP_INT
    CTRL --> APP_DTO

    WEB -->|ProjectReference| APP
    WEB -->|ProjectReference| INFRA
    INFRA -->|ProjectReference| APP
    INFRA -->|ProjectReference| DOM
    APP -->|ProjectReference| DOM

    APP_SVC --> APP_INT
    APP_SVC --> ENT
    INFRA_DI --> REPO
    INFRA_DI --> DBCTX
    REPO --> DBCTX --> PG
    EXT_SVC --> EXT
```

### Project Reference Rules (`.csproj`)
| Project | References | Allowed Dependencies |
|---|---|---|
| `TRAMSAPI.Domain` | *(None)* | Pure C# entities, `ISoftDeletable`, enums |
| `TRAMSAPI.Application` | `TRAMSAPI.Domain` | `BCrypt.Net-Next`, `Microsoft.Extensions.*` abstractions (`Caching`, `Configuration`, `DI`, `Logging`) |
| `TRAMSAPI.Infrastructure` | `TRAMSAPI.Application`, `TRAMSAPI.Domain` | EF Core + `Npgsql.EntityFrameworkCore.PostgreSQL`, `MailKit`, `System.IdentityModel.Tokens.Jwt`, `BCrypt.Net-Next` |
| `TRAMSAPI.Web` | `TRAMSAPI.Application`, `TRAMSAPI.Infrastructure` | ASP.NET Core `JwtBearer`, `Swashbuckle.AspNetCore`, `EF Core Design` |

> **Why this matters:** `Application` never references `EntityFrameworkCore` or `Npgsql` directly—it talks only to `I*Repository` and `ICurrentUser` interfaces. `Infrastructure` implements those repository interfaces using `ApplicationDbContext`.

---

## 2. Complete Folder Structure

### 2.1 Solution & Backend (`TRAMSAPI/`)

```text
TRAMSAPI/
├── TRAMSAPI.sln
├── Document/                                     # Project docs, DB table list, specs
│   ├── Developerfile.txt
│   ├── FacingIssues.txt
│   ├── tablestructure.txt
│   ├── TRAMS_A_to_Z_Project_Document.md
│   ├── TRAMS_API_Layer_And_Folder_Structure.md
│   └── TRAMS_Authentication_Password_Recovery_Specification.pdf
│
├── TRAMSAPI.Domain/                              # [Layer 1] Core Entities & Enums (No dependencies)
│   ├── Common/
│   │   └── ISoftDeletable.cs                     # Soft-delete marker (IsDelete)
│   ├── Entities/                                 # 32 PostgreSQL table entities
│   │   ├── TenantMaster.cs, User.cs, Role.cs, UserRoleMapping.cs, DriverOperatorDetail.cs
│   │   ├── MenuMaster.cs, ActionMaster.cs, MenuActionMapping.cs, AccessPermissionMapping.cs
│   │   ├── UserLoginHistory.cs, UserOtpVerification.cs
│   │   ├── VehicleCategory.cs, VehicleType.cs, VehicleBrand.cs, FuelType.cs, Vehicle.cs
│   │   ├── ImplementationMaster.cs, ImplementAsset.cs
│   │   ├── MaintenanceType.cs, VehicleMaintenanceRecord.cs
│   │   ├── ExpenseCategory.cs, Expense.cs
│   │   ├── RateCard.cs, Job.cs, AdditionalJob.cs, JobPayment.cs
│   │   ├── AccountNumber.cs, AmountTally.cs, SalaryConfig.cs
│   │   └── TableList.cs, DataAudit.cs, ErrorLog.cs
│   └── Enums/                                    # 10 enums stored as int in PostgreSQL
│       ├── AuditActionType.cs, EventType.cs, HttpMethodType.cs, OwnerShipType.cs
│       ├── Purpose.cs, SettlementType.cs, Status.cs, TransactionType.cs
│       └── UnitsType.cs, VehicleMasterStatus.cs
│
├── TRAMSAPI.Application/                         # [Layer 2] Business Rules, Contracts & DTOs
│   ├── DependencyInjection.cs                    # AddApplicationServices() -> registers all services
│   ├── Common/
│   │   ├── Caching/CacheKeys.cs                  # ActiveUserStatus, UserAllowedMenus, OTP keys
│   │   └── Exceptions/AppException.cs            # Custom HTTP-mapped exception types
│   ├── Serialization/
│   │   └── DateFormatJsonConverters.cs           # dd-MM-yyyy / ISO DateOnly JSON handling
│   ├── DTOs/                                     # Request, Response & Filter contracts per module
│   │   ├── Common/                               # ApiResponse<T>, PagedResultDto<T>, ServiceResult<T>
│   │   ├── Auth/, TenantRegistration/, Tenant/, Identity/, AccessControl/, Menu/
│   │   ├── VehicleCategories/, VehicleTypes/, VehicleBrands/, FuelTypes/, Vehicles/
│   │   ├── Implements/, MaintenanceTypes/, VehicleMaintenanceRecords/, Expenses/
│   │   ├── Operations/, Financials/, System/
│   ├── Interfaces/                               # Service + Repository contracts joined across layers
│   │   ├── Common/Services/                      # ICurrentUser, ITranslationService
│   │   ├── Auth/, TenantRegistration/, Menu/, System/, Maintenance/, Expenses/, VehicleMaster/  # Split Repositories/ & Services/
│   │   └── Identity/, AccessControl/, Implements/, Operations/, Financials/                     # Unified I*Module.cs contracts
│   └── Services/                                 # 19 files (BaseService + 31 business service classes)
│       ├── BaseService.cs                        # Centralized ExecuteAsync try/catch & DbUpdateException mapping
│       ├── AuthService.cs, TenantRegistrationService.cs, IdentityServices.cs
│       ├── AccessControlServices.cs, MenuService.cs, SystemLogService.cs
│       ├── VehicleCategoryService.cs, VehicleTypeService.cs, VehicleBrandService.cs, FuelTypeService.cs, VehicleService.cs
│       ├── ImplementServices.cs, MaintenanceTypeService.cs, VehicleMaintenanceRecordService.cs
│       └── ExpenseCategoryService.cs, ExpenseService.cs, OperationsServices.cs, FinancialServices.cs
│
├── TRAMSAPI.Infrastructure/                      # [Layer 3] EF Core, PostgreSQL & External Integrations
│   ├── DependencyInjection.cs                    # AddInfrastructureServices() -> DbContext, Repos, External Services
│   ├── Persistence/
│   │   ├── ApplicationDbContext.cs               # 32 DbSets, trams schema, soft-delete + DataAudit capture
│   │   ├── Configurations/                       # 32 IEntityTypeConfiguration<T> classes (tb_trams_*)
│   │   ├── Seeds/
│   │   │   ├── TableListSeedData.cs              # Seeds 32 table names into tb_trams_table_list
│   │   │   └── UserSeedData.cs                   # Seeds Tenant 1, 4 Global Roles (TenantId=0), Admin user
│   │   └── Migrations/                           # 6 EF Core migrations (13 .cs files incl. Designer + Snapshot)
│   ├── Repositories/                             # 18 EF Core repository implementations
│   │   ├── AuthRepository.cs, TenantRegistrationRepository.cs, IdentityRepository.cs
│   │   ├── AccessControlRepository.cs, MenuRepository.cs, SystemLogRepository.cs
│   │   ├── ImplementRepository.cs, MaintenanceTypeRepository.cs, VehicleMaintenanceRecordRepository.cs
│   │   ├── ExpenseCategoryRepository.cs, ExpenseRepository.cs, OperationsRepository.cs, FinancialRepository.cs
│   │   └── VehicleMaster/                        # FuelTypeRepository, VehicleBrandRepository, VehicleCategoryRepository, VehicleRepository, VehicleTypeRepository
│   └── Services/                                 # Infrastructure-only external adapters
│       ├── JwtTokenGenerator.cs                  # Signs JWT with user_id, tenant_id, is_system_user, phone_no, roles
│       ├── EmailNotificationService.cs           # MailKit SMTP sender for OTP emails
│       └── TranslationService.cs                 # Google GTX batch translation + IMemoryCache (24h TTL)
│
└── TRAMSAPI.Web/                                 # [Layer 4] ASP.NET Core Host, Middleware & Controllers
    ├── Program.cs                                # Boots DI, CORS, RateLimiter, JWT, Middleware, Swagger, /api/health
    ├── appsettings.json / appsettings.Development.json
    ├── Common/
    │   ├── ApiControllerBase.cs                  # TenantId / UserId resolution + ServiceResult -> IActionResult
    │   └── CurrentUser.cs                        # Implements ICurrentUser from HttpContext.User + X-Tenant-Id
    ├── Middleware/
    │   ├── GlobalExceptionMiddleware.cs          # Catches unhandled exceptions -> tb_trams_error_log + ApiResponse.Fail
    │   └── ActiveAccountValidationMiddleware.cs  # Rejects deactivated/deleted users or tenants (60s cache)
    ├── Serialization/
    │   └── DateFormatSupport.cs                  # DateOnlyModelBinderProvider & DateOnlyModelBinder
    └── Controllers/                              # 35 REST Controllers grouped by module
        ├── Auth/                                 # AuthController, TenantRegistrationController
        ├── Identity/                             # TenantsController, UsersController, RolesController, UserRolesController, DriversController
        ├── AccessControl/                        # MenuController, ActionsController, MenuActionsController, AccessPermissionsController
        ├── VehicleMaster/                        # VehicleCategoriesController, VehicleTypesController, VehicleBrandsController, FuelTypesController, VehiclesController
        ├── Implements/                           # ImplementationMastersController, ImplementAssetsController
        ├── Maintenance/                          # MaintenanceTypesController, VehicleMaintenanceRecordsController
        ├── Expenses/                             # ExpenseCategoriesController, ExpensesController
        ├── Operations/                           # RateCardsController, JobsController, AdditionalJobsController, JobPaymentsController
        ├── Financials/                           # AccountNumbersController, SalaryConfigsController, AmountTalliesController, ReportsController
        └── System/                               # DataAuditsController, ErrorLogsController, LoginHistoriesController, TablesController, TranslationController
```

### 2.2 Frontend (`TRAMSUI/`)

```text
TRAMSUI/
├── .env / .env.example                           # VITE_API_BASE_URL=/api, VITE_API_ORIGIN=http://localhost:5292, VITE_PORT=3000
├── vite.config.ts                                # Dev/Preview /api proxy + @ alias -> ./src
├── package.json                                  # React 18, Vite 5, Axios, Zustand, Motion, Tailwind CSS
└── src/
    ├── main.tsx                                  # Initializes errorLogger.initGlobalHandlers() & mounts <App />
    ├── App.tsx                                   # ErrorBoundary -> MotionConfig -> BrowserRouter -> ToastContainer -> AppRoutes
    ├── constants/index.ts                        # ROUTES, storage keys, API_BASE_URL, IS_NGROK_API
    ├── types/index.ts                            # TypeScript DTOs & Enums mirroring TRAMSAPI DTOs
    ├── services/                                 # Frontend API Layer
    │   ├── api.ts                                # Shared Axios instance + JWT / X-Tenant-Id / Accept-Language interceptors
    │   ├── crud.service.ts                       # Generic createCrudService<T>(basePath) factory
    │   ├── modules.service.ts                    # All endpoint services (usersService, vehiclesService, jobsService, ...)
    │   ├── auth.service.ts                       # Login, logout, /me, tenant-registration, OTP/password reset
    │   ├── translation.service.ts                # Queued dynamic batch translation via /system/translate
    │   └── errorLogger.service.ts                # Client error queue + /system/error-logs/client sync
    ├── store/                                    # Zustand State Management
    │   ├── authStore.ts                          # Token, user profile, activeTenantId switcher, logout
    │   ├── cacheStore.ts                         # Lookup cache (getOrFetch / invalidate)
    │   ├── preferencesStore.ts                   # Language (en/ta/hi), Theme, Voice language
    │   └── toastStore.ts                         # Global notifications
    ├── hooks/                                    # useAuth, usePaginatedResource, useTranslation, useVoiceInput
    ├── routes/                                   # AppRoutes.tsx, ProtectedRoute.tsx, RoleBasedRoute.tsx
    ├── layouts/                                  # AuthLayout.tsx, DashboardLayout.tsx, DriverLayout.tsx
    ├── components/
    │   ├── CarLoader.tsx, PageLoader.tsx         # Route and inline loaders
    │   ├── ui/                                   # Badge, Button, Card, DatePicker, Input, Modal, Select, Tabs, Textarea, smoke-login
    │   ├── common/                               # CrudPanel, DataTable, Navbar, PageHeader, PreferenceControls, GeneratedCodeBanner, VehicleLoader
    │   └── feedback/                             # Alert, EmptyState, ErrorBoundary, ToastContainer
    ├── features/                                 # 13 Domain Page Modules
    │   ├── auth/ (LoginPage, RegisterPage, ForgotPasswordPage)
    │   ├── dashboard/, organizations/, vehicles/, implements/, drivers/
    │   └── jobs/, maintenance/, expenses/, financials/, reports/, audit-logs/, settings/
    ├── i18n/translations.ts                      # Static UI dictionary (en, ta, hi)
    └── utils/                                    # index.ts (extractErrorMessage, HTTP/query helpers), translateNode.tsx
```

---

## 3. How the Layers Join Together at Runtime

### 3.1 Dependency Injection Assembly (`Program.cs`)
When `TRAMSAPI.Web` starts up, `Program.cs` joins the 4 layers in two calls:
1. `builder.Services.AddApplicationServices()` (`TRAMSAPI.Application/DependencyInjection.cs`): binds every `I*Service` interface to its concrete `*Service` implementation (scoped per HTTP request).
2. `builder.Services.AddInfrastructureServices(builder.Configuration)` (`TRAMSAPI.Infrastructure/DependencyInjection.cs`):
   - Registers `ApplicationDbContext` with PostgreSQL (`Npgsql`, `MigrationsHistoryTable("tb_trams_ef_migrations_history", "trams")`).
   - Registers all `I*Repository` interfaces to their EF Core repository classes.
   - Registers infrastructure adapters (`IJwtTokenGenerator`, `IOtpNotificationService`, `ITranslationService`).
3. `TRAMSAPI.Web` registers `IHttpContextAccessor` and `ICurrentUser` (`CurrentUser`) so both controllers and Application services can read the authenticated user and tenant context cleanly.

### 3.2 Full Request Lifecycle (UI → API → Database → UI)

```mermaid
sequenceDiagram
    autonumber
    participant UI as TRAMSUI (CrudPanel / Page)
    participant AX as Axios (services/api.ts)
    participant PRX as Vite Proxy (vite.config.ts)
    participant MW as ASP.NET Pipeline (Program.cs)
    participant CTRL as Controller (ApiControllerBase)
    participant SVC as Application Service (BaseService)
    participant REPO as Infrastructure Repository
    participant DB as ApplicationDbContext -> PostgreSQL

    UI->>AX: crudService.create(payload) / getAll(filter)
    AX->>AX: Attach Authorization Bearer, X-Tenant-Id (Developer), Accept-Language
    AX->>PRX: Request to API_BASE_URL (/api/...)
    PRX->>MW: Forward to TRAMSAPI.Web

    Note over MW: 1. UseCors("AllowAll")<br/>2. GlobalExceptionMiddleware<br/>3. UseStatusCodePages / UseSwagger()<br/>4. UseRateLimiter()<br/>5. UseAuthentication() (JWT)<br/>6. ActiveAccountValidationMiddleware (60s cache)<br/>7. UseAuthorization()

    MW->>CTRL: Route to [HttpGet/Post/Put/Delete] action
    CTRL->>CTRL: TryResolveTenantId / TryResolveMasterWriteContext via CurrentUser
    CTRL->>SVC: _service.ExecuteAsync(...)
    SVC->>REPO: Validate business rules + query/persist via I*Repository
    REPO->>DB: LINQ / EF Core -> SaveChangesAsync()
    Note over DB: ApplySoftDeleteRules() (ISoftDeletable sets IsDelete = true)<br/>CapturePendingAuditEntries() creates DataAudit INSERT/UPDATE/DELETE
    DB-->>REPO: Entity / Result
    REPO-->>SVC: Domain Entity / Paged Tuple
    SVC-->>CTRL: ServiceResult<T> (StatusCode + ApiResponse<T>)
    CTRL-->>AX: HTTP Status + Uniform ApiResponse<T> JSON
    AX-->>UI: 2xx updates UI or cache | 401 clears session & goes /login | >=500 or network triggers errorLogger
```

### 3.3 Key Cross-Layer Contracts That Connect Everything

1. **Tenant & User Context (`CurrentUser` ↔ `ICurrentUser` ↔ `ApiControllerBase`):**
   - `JwtTokenGenerator` embeds `sub`, `NameIdentifier`, `Name`, `user_id`, `tenant_id`, `is_system_user`, `phone_no`, optional `email`, and `ClaimTypes.Role` into the JWT at login.
   - `CurrentUser` (`TRAMSAPI.Web/Common/CurrentUser.cs`) implements `ICurrentUser` (`TRAMSAPI.Application`) by reading those claims plus the optional `X-Tenant-Id` header.
   - `ApiControllerBase` enforces tenant isolation:
     - Normal users are strictly locked to their JWT `tenant_id` (passing another tenant ID returns `403 Forbidden`).
     - Verified active system `Developer` users (`isSystemUser === true` with role `Developer`) can pass `X-Tenant-Id: 0` (global masters) or `X-Tenant-Id: <tenantId>` (tenant inspection) via the UI **Tenant Switcher** (`PreferenceControls.tsx` + `authStore.ts`).

2. **Uniform Result & Error Pipeline (`BaseService` + `ServiceResult<T>` + `ApiResponse<T>` + `GlobalExceptionMiddleware`):**
   - Application services wrap operations in `BaseService.ExecuteAsync(...)`, catching domain/EF/PostgreSQL exceptions (such as unique `23505`, FK `23503`, null `23502`, string truncation `22001`) and returning `ServiceResult<T>` (`200`, `201`, `400`, `401`, `403`, `404`, `408`, `409`, `500`, `503`).
   - Controllers convert `ServiceResult<T>` to HTTP responses using `FromServiceResult(result)` or `CreatedFromServiceResult(...)`.
   - Any unhandled exception outside services is caught by `GlobalExceptionMiddleware`, persisted into `trams.tb_trams_error_log`, and returned as `ApiResponse.Fail(...)`.
   - On the frontend, `api.ts` intercepts `>= 500` / `408` / network failures and sends them via `errorLogger.service.ts` (`POST /api/system/error-logs/client`), queuing offline failures in `localStorage`.

3. **Automatic Soft-Delete & Data Auditing (`ApplicationDbContext`):**
   - Entity configuration classes apply global query filters (`builder.HasQueryFilter(e => !e.IsDelete)`) so soft-deleted rows are automatically excluded across queries.
   - `ApplicationDbContext.SaveChangesAsync()` calls `ApplySoftDeleteRules()` (converting `EntityState.Deleted` on `ISoftDeletable` entities to `IsDelete = true`, while protecting system roles and system users) and `CapturePendingAuditEntries()` (writing row-level JSON diffs into `tb_trams_data_audit`, skipping log/system tables and redacting `SensitiveAuditProperties`: `PasswordHash`, `ProfileImage`, and `OtpHash`).

4. **Frontend API Routing (`vite.config.ts` + `constants/index.ts`):**
   - `API_BASE_URL` in `TRAMSUI/src/constants/index.ts` normalizes `VITE_API_BASE_URL` / `VITE_API_ORIGIN` and automatically falls back to `/api` when a loopback URL (`localhost`, `127.0.0.1`, `[::1]`) is accessed from a non-loopback origin (such as an `ngrok` tunnel), preventing browser `loopback` CORS blocks.
   - Both Vite `server` and `preview` modes in `TRAMSUI/vite.config.ts` proxy `/api` to `VITE_API_ORIGIN` (or `VITE_API_BASE_URL` origin, defaulting to `http://localhost:5292`), injecting `ngrok-skip-browser-warning` when targeting an ngrok host.

---

## 4. Module-by-Module Cross-Layer File Map

Every feature joins files across all 5 layers along the exact same pattern:

| Domain Module | Domain (`Entities`) | Application (`DTOs`, `Interfaces`, `Services`) | Infrastructure (`Repositories`, `Persistence`) | Web (`Controllers`) | Frontend (`TRAMSUI`) |
|---|---|---|---|---|---|
| **Auth & Onboarding** | `TenantMaster`, `User`, `UserOtpVerification`, `UserLoginHistory` | `Auth/*`, `TenantRegistration/*`, `AuthService`, `TenantRegistrationService` | `AuthRepository`, `TenantRegistrationRepository`, `JwtTokenGenerator`, `EmailNotificationService` | `AuthController`, `TenantRegistrationController` | `auth.service.ts`, `authStore.ts`, `LoginPage`, `RegisterPage`, `ForgotPasswordPage` |
| **Tenants, Users, Roles & Drivers** | `TenantMaster`, `User`, `Role`, `UserRoleMapping`, `DriverOperatorDetail` | `Tenant/*`, `Identity/*`, `IIdentityModule`, `IdentityServices` (`Tenant`, `User`, `Role`, `UserRole`, `Driver`) | `IdentityRepository`, `UserSeedData` (4 global roles: `Developer`, `Owner`, `Client/Customer`, `Driver`) | `TenantsController`, `UsersController`, `RolesController`, `UserRolesController`, `DriversController` | `tenantsService`, `usersService`, `rolesService`, `userRolesService`, `driversService`, `OrganizationsPage`, `DriversPage`, `SettingsPage` |
| **RBAC & Menus** | `MenuMaster`, `ActionMaster`, `MenuActionMapping`, `AccessPermissionMapping` | `Menu/*`, `AccessControl/*`, `IAccessControlModule`, `MenuService`, `AccessControlServices` | `MenuRepository`, `AccessControlRepository` | `MenuController`, `ActionsController`, `MenuActionsController`, `AccessPermissionsController` | `menusService`, `actionsService`, `menuActionsService`, `accessPermissionsService`, `SettingsPage` |
| **Vehicle Master & Fleet** | `VehicleCategory`, `VehicleType`, `VehicleBrand`, `FuelType`, `Vehicle` | `VehicleCategories/*`, `VehicleTypes/*`, `VehicleBrands/*`, `FuelTypes/*`, `Vehicles/*`, `*Service` | `Repositories/VehicleMaster/*` (5 repositories) | `Controllers/VehicleMaster/*` (5 controllers under `/api/vehicle-master/*`) | `vehicleCategoriesService`, `vehicleTypesService`, `vehicleBrandsService`, `fuelTypesService`, `vehiclesService`, `VehiclesPage` |
| **Implements** | `ImplementationMaster` (`VehicleTypeId`), `ImplementAsset` | `Implements/*`, `IImplementModule`, `ImplementServices` (`ImplementationMasterService`, `ImplementAssetService`) | `ImplementRepository` | `ImplementationMastersController`, `ImplementAssetsController` | `implementationMastersService`, `implementAssetsService`, `ImplementsPage` |
| **Maintenance** | `MaintenanceType`, `VehicleMaintenanceRecord` | `MaintenanceTypes/*`, `VehicleMaintenanceRecords/*`, `MaintenanceTypeService`, `VehicleMaintenanceRecordService` | `MaintenanceTypeRepository`, `VehicleMaintenanceRecordRepository` | `MaintenanceTypesController`, `VehicleMaintenanceRecordsController` | `maintenanceTypesService`, `maintenanceRecordsService`, `MaintenancePage` |
| **Expenses** | `ExpenseCategory`, `Expense` | `Expenses/*`, `ExpenseCategoryService`, `ExpenseService` | `ExpenseCategoryRepository`, `ExpenseRepository` | `ExpenseCategoriesController`, `ExpensesController` | `expenseCategoriesService`, `expensesService`, `ExpensesPage` |
| **Operations & Billing** | `RateCard`, `Job`, `AdditionalJob`, `JobPayment` | `Operations/*`, `IOperationsModule`, `OperationsServices` | `OperationsRepository` | `RateCardsController`, `JobsController`, `AdditionalJobsController`, `JobPaymentsController` | `rateCardsService`, `jobsService`, `additionalJobsService`, `jobPaymentsService`, `JobsPage` |
| **Financials & Reports** | `AccountNumber`, `SalaryConfig`, `AmountTally` | `Financials/*`, `IFinancialModule`, `FinancialServices` (`AccountNumber`, `AmountTally`, `SalaryConfig`, `Report`) | `FinancialRepository` | `AccountNumbersController`, `SalaryConfigsController`, `AmountTalliesController`, `ReportsController` | `accountNumbersService`, `salaryConfigsService`, `amountTalliesService`, `reportsService`, `FinancialsPage`, `ReportsPage`, `DashboardPage` |
| **System, Audits & Localization** | `TableList`, `DataAudit`, `ErrorLog` | `System/*`, `ISystemLogService`, `ITranslationService`, `SystemLogService` | `SystemLogRepository`, `TranslationService`, `TableListSeedData` | `DataAuditsController`, `ErrorLogsController`, `LoginHistoriesController`, `TablesController`, `TranslationController` | `systemLogsService`, `errorLogger.service.ts`, `translation.service.ts`, `AuditLogsPage` |

---

## 5. Recipe: How to Add a New Module Across All Layers

When adding a new feature (e.g., `FuelLog`), follow this exact bottom-up wiring order:

1. **Domain (`TRAMSAPI.Domain`):**
   - Add `Entities/<Entity>.cs` (implement `ISoftDeletable` if soft-delete + `DataAudit` are desired).
2. **Infrastructure Persistence (`TRAMSAPI.Infrastructure`):**
   - Add `Persistence/Configurations/<Entity>Configuration.cs` mapping table `tb_trams_<snake_case>` and `builder.HasQueryFilter(e => !e.IsDelete)`.
   - Add `DbSet<Entity>` to `ApplicationDbContext.cs` (and register table name in `TableListSeedData.cs` if tracked).
   - Generate & apply EF migration (`dotnet ef migrations add ...` -> `dotnet ef database update`).
3. **Application Contracts & Logic (`TRAMSAPI.Application`):**
   - Add DTOs in `DTOs/<Module>/`.
   - Define `I<Module>Repository` and `I<Module>Service` in `Interfaces/<Module>/`.
   - Implement `<Module>Service : BaseService, I<Module>Service` in `Services/` returning `ServiceResult<T>`.
   - Register `services.AddScoped<I<Module>Service, <Module>Service>()` in `TRAMSAPI.Application/DependencyInjection.cs`.
4. **Infrastructure Repository (`TRAMSAPI.Infrastructure`):**
   - Implement `I<Module>Repository` in `Repositories/`.
   - Register `services.AddScoped<I<Module>Repository, <Module>Repository>()` in `TRAMSAPI.Infrastructure/DependencyInjection.cs`.
5. **Web API Controller (`TRAMSAPI.Web`):**
   - Add `Controllers/<Module>/<Module>Controller : ApiControllerBase` using `TryResolveTenantId` / `TryResolveMasterWriteContext` and returning `FromServiceResult(...)`.
6. **Frontend (`TRAMSUI/src`):**
   - Add DTO interface in `types/index.ts`.
   - Add `createCrudService<TDto>('/<route>')` export in `services/modules.service.ts`.
   - Build feature page in `features/<module>/` (reusing `CrudPanel` / `DataTable`) and register route in `constants/index.ts` and `routes/AppRoutes.tsx`.
