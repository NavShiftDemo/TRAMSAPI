using System.ComponentModel.DataAnnotations;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Application.DTOs.System;

public class ErrorLogFilterDto : PaginationFilterDto
{
    public long? UserId { get; set; }
    public string? Source { get; set; }
    public int? StatusCode { get; set; }
    public HttpMethodType? HttpMethod { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

public class ErrorLogDto
{
    public long ErrorLogId { get; set; }
    public long? TenantId { get; set; }
    public long? UserId { get; set; }
    public string? RequestPath { get; set; }
    public HttpMethodType? HttpMethod { get; set; }
    public string? HttpMethodLabel => HttpMethod?.ToString();
    public int? StatusCode { get; set; }
    public string? ErrorMessage { get; set; }
    public string? ExceptionType { get; set; }
    public string? StackTrace { get; set; }
    public string? Source { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateClientErrorLogRequest
{
    [MaxLength(500)]
    public string? RequestPath { get; set; }

    public string? HttpMethod { get; set; }

    public int? StatusCode { get; set; }

    [Required]
    public string ErrorMessage { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? ExceptionType { get; set; }

    public string? StackTrace { get; set; }

    [MaxLength(255)]
    public string? Source { get; set; } = "UI";
}

public class DataAuditFilterDto : PaginationFilterDto
{
    public string? TableName { get; set; }
    public string? RecordId { get; set; }
    public AuditActionType? Action { get; set; }
    public long? UserId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

public class DataAuditDto
{
    public long DataAuditId { get; set; }
    public long? TenantId { get; set; }
    public string TableName { get; set; } = string.Empty;
    public string RecordId { get; set; } = string.Empty;
    public AuditActionType Action { get; set; }
    public string ActionLabel => Action.ToString();
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? ChangedColumns { get; set; }
    public long? UserId { get; set; }
    public DateTime Timestamp { get; set; }
}

public class TableListDto
{
    public long TableListId { get; set; }
    public string TableName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class UserLoginHistoryFilterDto : PaginationFilterDto
{
    public long? UserId { get; set; }
    public EventType? EventType { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

public class UserLoginHistoryDto
{
    public long LoginHistoryId { get; set; }
    public long? TenantId { get; set; }
    public long? UserId { get; set; }
    public string? UserName { get; set; }
    public string? UserEmail { get; set; }
    public EventType EventType { get; set; }
    public string EventTypeLabel => EventType.ToString();
    public DateTime EventTime { get; set; }
    public string? IpAddress { get; set; }
    public string? DeviceInfo { get; set; }
}
