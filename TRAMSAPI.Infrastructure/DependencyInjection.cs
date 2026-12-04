using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Application.Services;
using TRAMSAPI.Infrastructure.Persistence;
using TRAMSAPI.Infrastructure.Repositories;
using TRAMSAPI.Infrastructure.Repositories.VehicleMaster;
using TRAMSAPI.Infrastructure.Services;

namespace TRAMSAPI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddMemoryCache();

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(
                connectionString,
                b =>
                {
                    b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                    b.MigrationsHistoryTable("tb_trams_ef_migrations_history", "trams");
                });
        });

        // Core & System Repositories
        services.AddScoped<ITenantRegistrationRepository, TenantRegistrationRepository>();
        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddScoped<ISystemLogRepository, SystemLogRepository>();
        services.AddScoped<IMenuRepository, MenuRepository>();
        services.AddScoped<IIdentityRepository, IdentityRepository>();
        services.AddScoped<IAccessControlRepository, AccessControlRepository>();
        services.AddScoped<IImplementRepository, ImplementRepository>();
        services.AddScoped<IOperationsRepository, OperationsRepository>();
        services.AddScoped<IFinancialRepository, FinancialRepository>();
        services.AddScoped<IMaintenanceTypeRepository, MaintenanceTypeRepository>();
        services.AddScoped<IVehicleMaintenanceRecordRepository, VehicleMaintenanceRecordRepository>();
        services.AddScoped<IExpenseCategoryRepository, ExpenseCategoryRepository>();
        services.AddScoped<IExpenseRepository, ExpenseRepository>();

        // Infrastructure Services
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IOtpNotificationService, EmailNotificationService>();
        // services.AddScoped<ITranslationService, TranslationService>();

        // Vehicle Master Repositories
        services.AddScoped<IVehicleCategoryRepository, VehicleCategoryRepository>();
        services.AddScoped<IVehicleTypeRepository, VehicleTypeRepository>();
        services.AddScoped<IVehicleBrandRepository, VehicleBrandRepository>();
        services.AddScoped<IFuelTypeRepository, FuelTypeRepository>();
        services.AddScoped<IVehicleRepository, VehicleRepository>();

        // Vehicle Master Application Services
        services.AddScoped<IVehicleCategoryService, VehicleCategoryService>();
        services.AddScoped<IVehicleTypeService, VehicleTypeService>();
        services.AddScoped<IVehicleBrandService, VehicleBrandService>();
        services.AddScoped<IFuelTypeService, FuelTypeService>();
        services.AddScoped<IVehicleService, VehicleService>();

        // Role Repositories
        // services.AddScoped<IRoleRepository, RoleRepository>();

        return services;
    }
}
