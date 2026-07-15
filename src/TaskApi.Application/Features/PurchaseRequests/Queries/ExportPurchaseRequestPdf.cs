using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TaskApi.Application.Common;

namespace TaskApi.Application.Features.PurchaseRequests.Queries;

public record ExportPurchaseRequestPdf : IAuthorizedRequest<Result<FileExport>>
{
    public Guid Id { get; set; }
}

public class ExportPurchaseRequestPdfHandler(IContext context)
    : IRequestHandler<ExportPurchaseRequestPdf, Result<FileExport>>
{
    public async Task<Result<FileExport>> Handle(ExportPurchaseRequestPdf request, CancellationToken ct)
    {
        var pr = await context.PurchaseRequests
            .AsNoTracking()
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);
        if (pr is null) return Result.NotFound("Purchase request not found");

        var culture = CultureInfo.InvariantCulture;

        var bytes = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(30);
                page.Size(PageSizes.A4);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Column(header =>
                {
                    header.Item().Text("Purchase Request").FontSize(18).Bold();
                    header.Item().Text(pr.RequestNo).FontSize(12).SemiBold();
                });

                page.Content().PaddingVertical(10).Column(column =>
                {
                    column.Spacing(4);
                    column.Item().Text($"PO Number: {pr.PoNumber ?? "-"}");
                    column.Item().Text($"Request Date: {pr.RequestDate.ToString("yyyy-MM-dd HH:mm", culture)}");
                    column.Item().Text($"Department: {pr.DepartmentId.Value}");
                    column.Item().Text($"Status: {pr.Status}");

                    column.Item().PaddingTop(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(4);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                        });

                        table.Header(head =>
                        {
                            head.Cell().Element(HeaderCell).Text("Item");
                            head.Cell().Element(HeaderCell).AlignRight().Text("Qty");
                            head.Cell().Element(HeaderCell).AlignRight().Text("Price");
                            head.Cell().Element(HeaderCell).AlignRight().Text("Total");
                        });

                        foreach (var item in pr.Items)
                        {
                            table.Cell().Element(BodyCell).Text(item.ItemName);
                            table.Cell().Element(BodyCell).AlignRight().Text(item.Qty.ToString(culture));
                            table.Cell().Element(BodyCell).AlignRight().Text(item.Price.ToString("#,##0.00", culture));
                            table.Cell().Element(BodyCell).AlignRight().Text(item.Total.ToString("#,##0.00", culture));
                        }
                    });

                    column.Item().PaddingTop(10).AlignRight()
                        .Text($"Grand Total: {pr.GrandTotal.ToString("#,##0.00", culture)}").Bold();
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Generated ");
                    x.Span(DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm", culture) + " UTC");
                });
            });
        }).GeneratePdf();

        var fileName = $"{pr.RequestNo}.pdf";
        return Result.Success(new FileExport(bytes, fileName, "application/pdf"));

        static IContainer HeaderCell(IContainer c) =>
            c.BorderBottom(1).PaddingVertical(4).DefaultTextStyle(t => t.SemiBold());

        static IContainer BodyCell(IContainer c) =>
            c.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(3);
    }
}
