using Microsoft.Extensions.DependencyInjection;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Application.Services;

namespace TRAMSAPI.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IMaintenanceTypeService, MaintenanceTypeService>();
        services.AddScoped<IVehicleMaintenanceRecordService, VehicleMaintenanceRecordService>();
        services.AddScoped<IRoleService, RoleService>();

        return services;
    }
}
