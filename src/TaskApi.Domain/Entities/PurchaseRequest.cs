using System;
using System.Collections.Generic;
using TaskApi.Domain.Entities.Common;
using TaskApi.Domain.Entities.Enums;

namespace TaskApi.Domain.Entities;

public class PurchaseRequest : AuditableEntity<Guid>
{
    public override Guid Id { get; set; }
    public required string RequestNo { get; set; }
    public string? PoNumber { get; set; }
    public DateTime RequestDate { get; set; }
    public required DepartmentId DepartmentId { get; set; }
    public PurchaseRequestStatus Status { get; set; }
    public decimal GrandTotal { get; set; }
    public int LineOrder { get; set; }

    public List<PurchaseRequestItem> Items { get; set; } = [];
    public List<PurchaseRequestLine> Lines { get; set; } = [];
    public List<PurchaseRequestLineHistory> Histories { get; set; } = [];
    public List<PurchaseRequestLog> Logs { get; set; } = [];
}
