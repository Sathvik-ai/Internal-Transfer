using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Nalashaa.WarehouseManagement.Domain.Repositories.Transactional;

namespace Nalashaa.WarehouseManagement.InternalTransfer.Api.Services;

public static class DispatchNoteDocument
{
    public static byte[] Generate(IReadOnlyList<DispatchNoteRow> rows)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var first = rows[0];

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(36);
                page.DefaultTextStyle(x => x.FontSize(10));

                // ?? Header ?????????????????????????????????????????????????
                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Text("NALASHAA WAREHOUSE MANAGEMENT")
                            .FontSize(14).Bold();
                        row.ConstantItem(160).AlignRight().Text(text =>
                        {
                            text.Span("Dispatch Note  ").Bold();
                            text.Span(first.DispatchNumber).FontColor(Colors.Blue.Darken2);
                        });
                    });
                    col.Item().PaddingTop(4).LineHorizontal(1);
                });

                // ?? Content ????????????????????????????????????????????????
                page.Content().PaddingTop(12).Column(col =>
                {
                    // Order meta
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn();
                            c.RelativeColumn();
                            c.RelativeColumn();
                            c.RelativeColumn();
                        });

                        table.Cell().LabelCell("Order Number");
                        table.Cell().ValueCell(first.OrderNumber);
                        table.Cell().LabelCell("Dispatch Date");
                        table.Cell().ValueCell(first.DispatchDate.ToString("dd-MMM-yyyy HH:mm") + " UTC");

                        table.Cell().LabelCell("From Facility");
                        table.Cell().ValueCell(first.SourceFacilityName);
                        table.Cell().LabelCell("To Facility");
                        table.Cell().ValueCell(first.DestinationFacilityName);
                    });

                    col.Item().PaddingTop(16).Text("Product Details").Bold().FontSize(11);
                    col.Item().PaddingTop(6).Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.ConstantColumn(30);
                            c.RelativeColumn(3);
                            c.RelativeColumn(2);
                            c.RelativeColumn(2);
                            c.RelativeColumn(1);
                        });

                        // Header row
                        table.Header(header =>
                        {
                            header.Cell().HeaderCell("#");
                            header.Cell().HeaderCell("Product Code (SKU)");
                            header.Cell().HeaderCell("Lot Number");
                            header.Cell().HeaderCell("Dispatched Qty");
                            header.Cell().HeaderCell("UOM");
                        });

                        // Data rows
                        int seq = 1;
                        foreach (var row in rows)
                        {
                            bool odd = seq % 2 != 0;
                            table.Cell().RowCell(seq.ToString(), odd);
                            table.Cell().RowCell(row.ProductCode, odd);
                            table.Cell().RowCell(row.LotNumber, odd);
                            table.Cell().RowCell(row.DispatchedQty.ToString("N4"), odd);
                            table.Cell().RowCell(row.Uom, odd);
                            seq++;
                        }
                    });

                    col.Item().PaddingTop(24).Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("Prepared By").Bold();
                            c.Item().PaddingTop(20).LineHorizontal(1);
                            c.Item().Text("Signature / Date").FontSize(8).FontColor(Colors.Grey.Darken1);
                        });
                        row.ConstantItem(40);
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("QC Checked By").Bold();
                            c.Item().PaddingTop(20).LineHorizontal(1);
                            c.Item().Text("Signature / Date").FontSize(8).FontColor(Colors.Grey.Darken1);
                        });
                        row.ConstantItem(40);
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("Authorised By").Bold();
                            c.Item().PaddingTop(20).LineHorizontal(1);
                            c.Item().Text("Signature / Date").FontSize(8).FontColor(Colors.Grey.Darken1);
                        });
                    });
                });

                // ?? Footer ?????????????????????????????????????????????????
                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Generated: ").FontSize(8).FontColor(Colors.Grey.Medium);
                    text.Span(DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss") + " UTC")
                        .FontSize(8).FontColor(Colors.Grey.Medium);
                    text.Span("   |   Page ").FontSize(8).FontColor(Colors.Grey.Medium);
                    text.CurrentPageNumber().FontSize(8);
                    text.Span(" of ").FontSize(8).FontColor(Colors.Grey.Medium);
                    text.TotalPages().FontSize(8);
                });
            });
        }).GeneratePdf();
    }
}

// ?? QuestPDF cell extension helpers ??????????????????????????????????????????
internal static class CellExtensions
{
    internal static void LabelCell(this IContainer cell, string text)
        => cell.PaddingVertical(4).PaddingRight(6).Text(text).Bold().FontSize(9);

    internal static void ValueCell(this IContainer cell, string text)
        => cell.PaddingVertical(4).Text(text).FontSize(9);

    internal static void HeaderCell(this IContainer cell, string text)
        => cell.Background(Colors.Grey.Lighten1)
               .Padding(5)
               .Text(text).Bold().FontSize(9);

    internal static void RowCell(this IContainer cell, string text, bool odd)
        => cell.Background(odd ? Colors.White : Colors.Grey.Lighten3)
               .Padding(5)
               .Text(text).FontSize(9);
}
