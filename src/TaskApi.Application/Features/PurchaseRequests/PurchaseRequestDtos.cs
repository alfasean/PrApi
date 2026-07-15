using System;
using System.Collections.Generic;
using TaskApi.Domain.Entities.Enums;

namespace TaskApi.Application.Features.PurchaseRequests;

public record PurchaseRequestItemInput
{
    public Guid ProductId { get; set; }
    public int Qty { get; set; }
    public decimal? Price { get; set; }
}

public record PurchaseRequestListDto
{
    public Guid Id { get; set; }
    public string RequestNo { get; set; } = string.Empty;
    public string? PoNumber { get; set; }
    public DateTime RequestDate { get; set; }
    public string DepartmentId { get; set; } = string.Empty;
    public PurchaseRequestStatus Status { get; set; }
    public decimal GrandTotal { get; set; }
    public int ItemCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public record PurchaseRequestItemDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int Qty { get; set; }
    public decimal Price { get; set; }
    public decimal Total { get; set; }
}

public record PurchaseRequestCandidateDto
{
    public Guid Id { get; set; }
    public Guid? PurchaseRequestLineHistoryId { get; set; }
    public string? CandidateId { get; set; }
    public string? DepartmentId { get; set; }
}

public record PurchaseRequestLineDto
{
    public Guid Id { get; set; }
    public int Order { get; set; }
    public PurchaseRequestLineType Type { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<PurchaseRequestCandidateDto> Candidates { get; set; } = [];
}

public record PurchaseRequestHistoryDto
{
    public Guid Id { get; set; }
    public PurchaseRequestLineType Type { get; set; }
    public PurchaseRequestLineHistoryStatus Status { get; set; }
    public string? Notes { get; set; }
    public string ActionById { get; set; } = string.Empty;
    public DateTime ActionAt { get; set; }
}

public record PurchaseRequestLogDto
{
    public Guid Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public string ActionById { get; set; } = string.Empty;
    public DateTime ActionAt { get; set; }
}

public record PurchaseRequestDetailDto
{
    public Guid Id { get; set; }
    public string RequestNo { get; set; } = string.Empty;
    public string? PoNumber { get; set; }
    public DateTime RequestDate { get; set; }
    public string DepartmentId { get; set; } = string.Empty;
    public PurchaseRequestStatus Status { get; set; }
    public decimal GrandTotal { get; set; }
    public int LineOrder { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedById { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedById { get; set; }
    public List<PurchaseRequestItemDto> Items { get; set; } = [];
    public List<PurchaseRequestLineDto> Lines { get; set; } = [];
    public List<PurchaseRequestHistoryDto> Histories { get; set; } = [];
    public List<PurchaseRequestLogDto> Logs { get; set; } = [];
}

public record PurchaseRequestDashboardDto
{
    public int TotalRequest { get; set; }
    public int TotalApproved { get; set; }
    public int TotalRejected { get; set; }
    public int TotalPending { get; set; }
}
