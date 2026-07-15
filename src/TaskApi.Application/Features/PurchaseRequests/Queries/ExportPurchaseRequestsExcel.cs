using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Ardalis.Result;
using ClosedXML.Excel;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskApi.Application.Common;
using TaskApi.Domain.Entities.Common;
using TaskApi.Domain.Entities.Enums;

namespace TaskApi.Application.Features.PurchaseRequests.Queries;

public record ExportPurchaseRequestsExcel : IAuthorizedRequest<Result<FileExport>>
{
    public PurchaseRequestStatus? Status { get; set; }
    public string? DepartmentId { get; set; }
}

public class ExportPurchaseRequestsExcelHandler(IContext context)
    : IRequestHandler<ExportPurchaseRequestsExcel, Result<FileExport>>
{
    public async Task<Result<FileExport>> Handle(ExportPurchaseRequestsExcel request, CancellationToken ct)
    {
        var query = context.PurchaseRequests.AsNoTracking();
        if (request.Status.HasValue) query = query.Where(x => x.Status == request.Status.Value);
        if (!string.IsNullOrWhiteSpace(request.DepartmentId))
        {
            var departmentId = new DepartmentId(request.DepartmentId);
            query = query.Where(x => x.DepartmentId == departmentId);
        }

        var rows = await query
            .OrderByDescending(x => x.RequestDate)
            .Select(x => new
            {
                x.RequestNo,
                x.PoNumber,
                x.RequestDate,
                Department = x.DepartmentId.Value,
                x.Status,
                x.GrandTotal,
                ItemCount = x.Items.Count
            })
            .ToListAsync(ct);

        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("PurchaseRequests");

        var headers = new[] { "Request No", "PO Number", "Request Date", "Department", "Status", "Grand Total", "Items" };
        for (var i = 0; i < headers.Length; i++)
        {
            sheet.Cell(1, i + 1).Value = headers[i];
            sheet.Cell(1, i + 1).Style.Font.Bold = true;
        }

        var row = 2;
        foreach (var item in rows)
        {
            sheet.Cell(row, 1).Value = item.RequestNo;
            sheet.Cell(row, 2).Value = item.PoNumber ?? string.Empty;
            sheet.Cell(row, 3).Value = item.RequestDate;
            sheet.Cell(row, 3).Style.DateFormat.Format = "yyyy-mm-dd hh:mm";
            sheet.Cell(row, 4).Value = item.Department;
            sheet.Cell(row, 5).Value = item.Status.ToString();
            sheet.Cell(row, 6).Value = item.GrandTotal;
            sheet.Cell(row, 6).Style.NumberFormat.Format = "#,##0.00";
            sheet.Cell(row, 7).Value = item.ItemCount;
            row++;
        }

        sheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        var fileName = $"purchase-requests-{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx";
        var export = new FileExport(
            stream.ToArray(),
            fileName,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        return Result.Success(export);
    }
}
