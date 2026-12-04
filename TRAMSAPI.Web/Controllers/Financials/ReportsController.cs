using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.Financials;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Web.Common;

namespace TRAMSAPI.Web.Controllers.Financials;

[Route("api/reports")]
public class ReportsController : ApiControllerBase
{
    private readonly IReportService _service;

    public ReportsController(IReportService service, ICurrentUser currentUser) : base(currentUser)
    {
        _service = service;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard([FromQuery] long? tenantId, CancellationToken ct)
    {
        if (!TryResolveTenantId(tenantId, out var resolvedTenantId, out var error))
            return error!;

        var result = await _service.GetDashboardSummaryAsync(resolvedTenantId, ct);
        return FromServiceResult(result);
    }

    [HttpGet("financial")]
    public async Task<IActionResult> GetFinancial([FromQuery] ReportFilterDto filter, CancellationToken ct)
    {
        if (!TryResolveTenantId(filter.TenantId, out var resolvedTenantId, out var error))
            return error!;

        var result = await _service.GetFinancialReportAsync(resolvedTenantId, filter, ct);
        return FromServiceResult(result);
    }

    [HttpGet("vehicle-utilization")]
    public async Task<IActionResult> GetVehicleUtilization([FromQuery] ReportFilterDto filter, CancellationToken ct)
    {
        if (!TryResolveTenantId(filter.TenantId, out var resolvedTenantId, out var error))
            return error!;

        var result = await _service.GetVehicleUtilizationReportAsync(resolvedTenantId, filter, ct);
        return FromServiceResult(result);
    }

    [HttpGet("driver-payroll")]
    public async Task<IActionResult> GetDriverPayroll([FromQuery] ReportFilterDto filter, CancellationToken ct)
    {
        if (!TryResolveTenantId(filter.TenantId, out var resolvedTenantId, out var error))
            return error!;

        var result = await _service.GetDriverPayrollReportAsync(resolvedTenantId, filter, ct);
        return FromServiceResult(result);
    }
}
